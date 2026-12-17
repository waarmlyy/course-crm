import React, { useState } from "react";
import { AddButton, Empty, FormButtons, ManagerSelect, Options, dateTime, priorities, taskStatuses } from "./ui";

// Для datetime-local браузеру нужна местная дата вида 2026-12-17T15:00, без Z.
function localDeadline(iso) {
  if (!iso) return "";
  const date = new Date(iso);
  const local = date.getTime() - date.getTimezoneOffset() * 60000;
  return new Date(local).toISOString().slice(0, 16);
}

function TaskForm({ task, data, admin, save, close }) {
  const available = data.customers.filter(c => c.status !== "Archived" || c.id === task.customerId);
  // Задачу могут поручить менеджеру, у которого нет прав на карточку клиента.
  const hidden = task.id && !available.some(c => c.id === task.customerId);

  async function submit(event) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const values = {
      title: form.get("title").trim(),
      description: form.get("description").trim() || null,
      customerId: Number(form.get("customerId")),
      status: form.get("status"),
      priority: form.get("priority"),
      deadline: new Date(form.get("deadline")).toISOString()
    };
    if (admin) values.assignedToUserId = Number(form.get("assignedToUserId"));
    const ok = task.id
      ? await save("/tasks/" + task.id, "PUT", values)
      : await save("/tasks", "POST", values);
    if (ok) close();
  }

  return (
    <form className="panel editor" onSubmit={submit}>
      <h2 className="wide">{task.id ? "Редактирование задачи" : "Новая задача"}</h2>
      <label>Название<input name="title" required maxLength={200} defaultValue={task.title} /></label>
      <label>Срок (местное время)
        <input type="datetime-local" name="deadline" required defaultValue={localDeadline(task.deadline)} />
      </label>
      <label>Клиент
        <select name="customerId" required defaultValue={task.customerId ?? ""}>
          <option value="">Выберите клиента</option>
          {hidden && <option value={task.customerId}>Клиент №{task.customerId}</option>}
          {available.map(c => <option value={c.id} key={c.id}>{c.name} · №{c.id}</option>)}
        </select>
        {!available.length && !hidden && <small>Нужен хотя бы один неархивный клиент.</small>}
      </label>
      {admin && <ManagerSelect users={data.users} name="assignedToUserId" current={task.assignedToUserId} />}
      <label>Статус
        <select name="status" defaultValue={task.status || "New"}><Options labels={taskStatuses} /></select>
      </label>
      <label>Приоритет
        <select name="priority" defaultValue={task.priority || "Medium"}><Options labels={priorities} /></select>
      </label>
      <label className="wide">Описание
        <textarea name="description" rows={3} maxLength={2000} defaultValue={task.description} />
      </label>
      <FormButtons cancel={close} />
    </form>
  );
}

export default function Tasks({ data, admin, go, save }) {
  const [status, setStatus] = useState("");
  const [priority, setPriority] = useState("");
  const [editing, setEditing] = useState(null);

  const visible = data.tasks.filter(t =>
    (!status || t.status === status) && (!priority || t.priority === priority)
  );

  function remove(task) {
    if (window.confirm("Удалить задачу «" + task.title + "»?")) {
      save("/tasks/" + task.id, "DELETE");
    }
  }

  return (
    <>
      <header>
        <h1>Задачи</h1>
        {!editing && <AddButton onClick={() => setEditing({})}>Добавить задачу</AddButton>}
      </header>
      {editing ? (
        <TaskForm task={editing} data={data} admin={admin} save={save} close={() => setEditing(null)} />
      ) : (
        <>
          <div className="filters">
            <select aria-label="Статус задачи" value={status} onChange={e => setStatus(e.target.value)}>
              <option value="">Все статусы</option>
              <Options labels={taskStatuses} />
            </select>
            <select aria-label="Приоритет" value={priority} onChange={e => setPriority(e.target.value)}>
              <option value="">Все приоритеты</option>
              <Options labels={priorities} />
            </select>
          </div>
          {!visible.length && <Empty>Задач не найдено</Empty>}
          {visible.map(t => {
            const overdue = t.status !== "Completed" && new Date(t.deadline) < new Date();
            return (
              <article className="panel" key={t.id}>
                <div className="row">
                  <h2>{t.title}</h2>
                  <div className="actions">
                    <span className={"tag " + t.priority}>{priorities[t.priority]} приоритет</span>
                    <span className={"tag " + t.status}>{taskStatuses[t.status]}</span>
                  </div>
                </div>
                {t.description && <p className="note">{t.description}</p>}
                <div className="task-meta">
                  {t.customerName
                    ? <button className="link" onClick={() => go("details", t.customerId)}>{t.customerName}</button>
                    : <span>Клиент №{t.customerId}</span>}
                  <span>{t.assignedToUserName}</span>
                  <span className={overdue ? "danger" : ""}>
                    {overdue ? "Просрочено: " : "Срок: "}{dateTime(t.deadline)}
                  </span>
                  {t.completedAt && <span>Завершено: {dateTime(t.completedAt)}</span>}
                </div>
                <div className="actions">
                  <button className="link" onClick={() => setEditing(t)}>Изменить</button>
                  <button className="link danger" onClick={() => remove(t)}>Удалить</button>
                </div>
              </article>
            );
          })}
        </>
      )}
    </>
  );
}
