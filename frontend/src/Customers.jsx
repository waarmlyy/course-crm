import React, { useState } from "react";
import { ArrowLeft } from "lucide-react";
import { AddButton, Empty, FormButtons, ManagerSelect, Options, customerStatuses, dateTime, taskStatuses } from "./ui";
import { History } from "./Interactions";

function CustomerForm({ customer, users, admin, save, close }) {
  async function submit(event) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const values = {
      name: form.get("name").trim(),
      company: form.get("company").trim() || null,
      phone: form.get("phone").trim() || null,
      email: form.get("email").trim() || null,
      description: form.get("description").trim() || null,
      status: form.get("status")
    };
    if (admin) values.managerId = Number(form.get("managerId"));
    const ok = customer.id
      ? await save("/customers/" + customer.id, "PUT", values)
      : await save("/customers", "POST", values);
    if (ok) close();
  }

  return (
    <form className="panel editor" onSubmit={submit}>
      <h2 className="wide">{customer.id ? "Редактирование клиента" : "Новый клиент"}</h2>
      <label>Имя<input name="name" required maxLength={150} defaultValue={customer.name} /></label>
      <label>Компания<input name="company" maxLength={150} defaultValue={customer.company} /></label>
      <label>Телефон<input name="phone" type="tel" maxLength={40} defaultValue={customer.phone} /></label>
      <label>Почта<input name="email" type="email" maxLength={254} defaultValue={customer.email} /></label>
      <label>Статус
        <select name="status" defaultValue={customer.status || "New"}>
          {Object.keys(customerStatuses).map(key => (
            <option key={key} value={key} disabled={key === "Archived" && customer.status !== "Archived"}>
              {customerStatuses[key]}
            </option>
          ))}
        </select>
      </label>
      {admin && <ManagerSelect users={users} name="managerId" current={customer.managerId} />}
      <label className="wide">Описание
        <textarea name="description" rows={3} maxLength={2000} defaultValue={customer.description} />
      </label>
      <FormButtons cancel={close} />
    </form>
  );
}

export default function Customers({ data, admin, go, save }) {
  const [search, setSearch] = useState("");
  const [status, setStatus] = useState("");
  // null — форма закрыта, {} — создаём, объект с id — редактируем.
  const [editing, setEditing] = useState(null);

  const needle = search.toLowerCase().trim();
  const visible = data.customers.filter(c => {
    const text = [c.name, c.company, c.email, c.phone].join(" ").toLowerCase();
    return text.includes(needle) && (!status || c.status === status);
  });

  function archive(c) {
    if (window.confirm("Перенести в архив: " + c.name + "? История сохранится.")) {
      save("/customers/" + c.id, "DELETE");
    }
  }

  return (
    <>
      <header>
        <h1>Клиенты</h1>
        {!editing && <AddButton onClick={() => setEditing({})}>Добавить клиента</AddButton>}
      </header>
      {editing ? (
        <CustomerForm customer={editing} users={data.users} admin={admin} save={save} close={() => setEditing(null)} />
      ) : (
        <>
          <div className="filters">
            <input type="search" aria-label="Поиск клиентов" placeholder="Имя, компания, почта или телефон"
              value={search} onChange={e => setSearch(e.target.value)} />
            <select aria-label="Статус клиента" value={status} onChange={e => setStatus(e.target.value)}>
              <option value="">Все статусы</option>
              <Options labels={customerStatuses} />
            </select>
          </div>
          {!visible.length ? <Empty>Клиентов не найдено</Empty> : (
            <div className="panel table-wrap">
              <table>
                <thead><tr><th>Клиент</th><th>Контакты</th><th>Статус</th><th>Менеджер</th><th>Действия</th></tr></thead>
                <tbody>
                  {visible.map(c => (
                    <tr key={c.id}>
                      <td>
                        <button className="link" onClick={() => go("details", c.id)}>{c.name}</button>
                        <small>{c.company}</small>
                      </td>
                      <td>{c.phone || c.email || "—"}<small>{c.phone && c.email}</small></td>
                      <td><span className={"tag " + c.status}>{customerStatuses[c.status]}</span></td>
                      <td>{c.managerName}</td>
                      <td>
                        <div className="actions">
                          <button className="link" onClick={() => setEditing(c)}>Изменить</button>
                          {c.status !== "Archived" && <button className="link danger" onClick={() => archive(c)}>В архив</button>}
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </>
      )}
    </>
  );
}

export function CustomerDetails({ data, go, save }) {
  const c = data.customer;
  const tasks = data.tasks.filter(task => task.customerId === c.id);
  return (
    <>
      <button className="link" onClick={() => go("customers")}><ArrowLeft size={16} /> Все клиенты</button>
      <header>
        <h1>{c.name}</h1>
        <span className={"tag " + c.status}>{customerStatuses[c.status]}</span>
      </header>
      <section className="panel contacts">
        <div><small>Компания</small>{c.company || "—"}</div>
        <div><small>Менеджер</small>{c.managerName}</div>
        <div><small>Почта</small>{c.email || "—"}</div>
        <div><small>Телефон</small>{c.phone || "—"}</div>
        <div><small>Дата создания</small>{dateTime(c.createdAt)}</div>
        {c.description && <div className="wide note">{c.description}</div>}
      </section>
      <section>
        <h2>Задачи клиента</h2>
        {!tasks.length && <Empty>Нет доступных задач</Empty>}
        {tasks.map(task => (
          <article className="panel" key={task.id}>
            <div className="row">
              <strong>{task.title}</strong>
              <span className={"tag " + task.status}>{taskStatuses[task.status]}</span>
            </div>
            <small>{task.assignedToUserName} · срок {dateTime(task.deadline)}</small>
            {task.description && <p className="note">{task.description}</p>}
          </article>
        ))}
      </section>
      <History key={c.id} customer={c} history={data.history} save={save} />
    </>
  );
}
