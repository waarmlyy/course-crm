"""Локальная интеграционная проверка: только для отдельной тестовой базы.
Запуск из корня: CRM_RUN_SMOKE=1 python3 backend/tests/smoke.py
Сервер уже должен работать; нужны SeedAdmin__Email и SeedAdmin__Password.
Скрипт оставляет демонстрационные записи. Не запускайте его на рабочих данных.
"""
import json
import os
import secrets
from http.client import HTTPConnection

if os.getenv("CRM_RUN_SMOKE") != "1":
    raise SystemExit("Используйте только тестовую БД. Для подтверждения задайте CRM_RUN_SMOKE=1.")
if not __debug__:
    raise SystemExit("Запускайте Python без -O, иначе проверки assert будут пропущены.")

port = int(os.getenv("CRM_PORT", "5080"))


def api(method, path, token=None, data=None, expected=200):
    """Посылаем HTTP-запрос и сразу сравниваем статус с ожидаемым."""
    connection = HTTPConnection("127.0.0.1", port, timeout=15)
    headers = {"Content-Type": "application/json"}
    if token:
        headers["Authorization"] = "Bearer " + token
    body = json.dumps(data) if data is not None else None
    connection.request(method, "/api/" + path, body=body, headers=headers)
    response = connection.getresponse()
    content = response.read()
    connection.close()
    assert response.status == expected, (method, path, response.status, "вместо", expected)
    assert b"passwordhash" not in content.lower()
    return json.loads(content) if content else None


# 1. Первый администратор создан при старте. Без токена /me недоступен.
api("GET", "auth/me", expected=401)
credentials = {"email": os.environ["SeedAdmin__Email"], "password": os.environ["SeedAdmin__Password"]}
admin = api("POST", "auth/login", data=credentials)["token"]
assert api("GET", "auth/me", admin)["role"] == "Admin"
before = api("GET", "statistics", admin)

# 2. Два менеджера. Пароль генерируется в памяти для одного запуска.
suffix = secrets.token_hex(5)
anna = {"name": "Анна", "email": f"anna-{suffix}@example.test",
        "password": secrets.token_hex(12), "isActive": True}
ivan = {"name": "Иван", "email": f"ivan-{suffix}@example.test",
        "password": secrets.token_hex(12), "isActive": True}
anna_id = api("POST", "users", admin, anna, 201)["id"]
ivan_id = api("POST", "users", admin, ivan, 201)["id"]
assert {anna_id, ivan_id} <= {u["id"] for u in api("GET", "users", admin)}
api("POST", "users", admin, anna, 409)
a = api("POST", "auth/login", data=anna)["token"]
b = api("POST", "auth/login", data=ivan)["token"]
api("GET", "users", a, expected=403)
api("POST", "users", a, ivan, 403)

# 3. Без имени создать клиента нельзя. Анна видит своего клиента, Иван — нет.
api("POST", "customers", a, {"name": "  "}, 400)
client = {"name": "Маяк", "company": "Demo"}
c = api("POST", "customers", a, client, 201)
assert c["managerId"] == anna_id
customer = f'customers/{c["id"]}'
assert api("GET", "customers?search=demo&status=New", a) == [c]
assert api("GET", "customers", b) == []
api("GET", customer, b, expected=404)
api("PUT", customer, b, client, 404)
api("DELETE", customer, b, expected=404)
api("POST", "customers", a, {**client, "managerId": ivan_id}, 403)
assert api("PUT", customer, a, {**client, "status": "Contacted"})["status"] == "Contacted"

# 4. Автор контакта определяется сервером.
history = customer + "/interactions"
call = {"type": "Call", "description": "Согласовали встречу"}
assert api("POST", history, a, call, 201)["createdByUserId"] == anna_id
api("GET", history, b, expected=404)
api("POST", history, b, call, 404)

# 5. Прошедший срок и завершение меняют показатели в статистике.
work = {"customerId": c["id"], "title": "Позвонить", "priority": "High",
        "deadline": "2020-01-01T10:00:00Z"}
api("POST", "tasks", b, work, 404)
t = api("POST", "tasks", a, work, 201)
task = f'tasks/{t["id"]}'
assert api("GET", "tasks?status=New&priority=High", a) == [t]
assert api("GET", "tasks", b) == []
api("PUT", task, b, work, 404)
api("DELETE", task, b, expected=404)
stats = api("GET", "statistics", a)
assert stats["activeTasks"] == stats["overdueTasks"] == stats["totalInteractions"] == 1
assert stats["managers"] == [] and stats["activeManagers"] is None
done = api("PUT", task, a, {**work, "status": "Completed"})
assert done["completedAt"]
stats = api("GET", "statistics", a)
assert stats["completedTasks"] == 1 and stats["overdueTasks"] == 0
overall = api("GET", "statistics", admin)
assert overall["activeManagers"] == before["activeManagers"] + 2
assert any(m["id"] == anna_id and m["taskCount"] == m["customerCount"] == 1
           for m in overall["managers"])

# 6. Передача задачи не открывает исполнителю чужую карточку клиента.
api("PUT", task, admin, {**work, "assignedToUserId": ivan_id})
assert api("GET", "tasks", a) == []
assert api("GET", "tasks", b)[0]["customerName"] is None
assert api("PUT", task, b, work)["completedAt"] is None
api("GET", customer, b, expected=404)
api("PUT", customer, admin, {**client, "managerId": ivan_id})
api("GET", customer, a, expected=404)
assert api("GET", customer, b)["managerId"] == ivan_id

# 7. Архив сохраняет историю, задача удаляется, деактивация отзывает доступ.
api("DELETE", customer, b, expected=204)
assert api("GET", customer, admin)["status"] == "Archived"
assert api("GET", history, b)[0]["description"] == call["description"]
api("POST", history, b, call, 409)
api("DELETE", task, b, expected=204)
assert api("GET", "tasks", b) == []
api("PUT", f"users/{ivan_id}", admin, {"name": "Иван", "email": ivan["email"], "isActive": False})
api("GET", "auth/me", b, expected=401)
api("POST", "auth/login", data=ivan, expected=401)
print("OK: login, users, customers, interactions, tasks, statistics, archive, deactivation")
