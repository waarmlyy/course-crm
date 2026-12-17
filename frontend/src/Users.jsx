import React, { useState } from "react";
import { AddButton, Empty, FormButtons, dateTime } from "./ui";

export default function Users({ users, save }) {
  const [editing, setEditing] = useState(null);

  async function submit(event) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const values = {
      name: form.get("name").trim(),
      email: form.get("email").trim(),
      password: form.get("password") || null,
      isActive: form.has("isActive")
    };
    if (editing.isActive && !values.isActive && !window.confirm("Отключить доступ менеджера?")) return;
    const ok = editing.id
      ? await save("/users/" + editing.id, "PUT", values)
      : await save("/users", "POST", values);
    if (ok) setEditing(null);
  }

  return (
    <>
      <header>
        <h1>Менеджеры</h1>
        {!editing && <AddButton onClick={() => setEditing({})}>Добавить менеджера</AddButton>}
      </header>
      {editing ? (
        <form className="panel editor" onSubmit={submit}>
          <h2 className="wide">{editing.id ? "Редактирование менеджера" : "Новый менеджер"}</h2>
          <label>Имя<input name="name" required maxLength={100} defaultValue={editing.name} /></label>
          <label>Почта<input name="email" type="email" required maxLength={254} defaultValue={editing.email} /></label>
          <label>Пароль
            <input name="password" type="password" minLength={8} maxLength={128}
              autoComplete="new-password" required={!editing.id} />
            <small>{editing.id ? "Пустое поле оставит старый пароль." : "Не менее 8 символов."}</small>
          </label>
          <label className="check">
            <input type="checkbox" name="isActive" defaultChecked={editing.isActive ?? true} /> Доступ активен
          </label>
          <FormButtons cancel={() => setEditing(null)} />
        </form>
      ) : (
        !users.length ? <Empty>Менеджеров пока нет</Empty> : (
          <div className="panel table-wrap">
            <table>
              <thead><tr><th>Имя</th><th>Почта</th><th>Создан</th><th>Доступ</th><th>Действия</th></tr></thead>
              <tbody>
                {users.map(user => (
                  <tr key={user.id}>
                    <td>{user.name}</td>
                    <td>{user.email}</td>
                    <td>{dateTime(user.createdAt)}</td>
                    <td><span className={user.isActive ? "tag Completed" : "tag Archived"}>
                      {user.isActive ? "Активен" : "Отключён"}
                    </span></td>
                    <td><button className="link" onClick={() => setEditing(user)}>Изменить</button></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )
      )}
    </>
  );
}
