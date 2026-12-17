import React, { useState } from "react";
import { AddButton, Empty, FormButtons, Options, dateTime, interactionTypes } from "./ui";

export function History({ customer, history, save }) {
  const [adding, setAdding] = useState(false);

  async function submit(event) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const values = { type: form.get("type"), description: form.get("description").trim() };
    const ok = await save("/customers/" + customer.id + "/interactions", "POST", values);
    if (ok) setAdding(false);
  }

  return (
    <section>
      <div className="row">
        <h2>История общения</h2>
        {!adding && customer.status !== "Archived" &&
          <AddButton onClick={() => setAdding(true)}>Добавить запись</AddButton>}
      </div>
      {adding && (
        <form className="panel editor" onSubmit={submit}>
          <label>Тип
            <select name="type"><Options labels={interactionTypes} /></select>
          </label>
          <label className="wide">Описание
            <textarea name="description" required maxLength={2000} rows={3} />
          </label>
          <FormButtons cancel={() => setAdding(false)} />
        </form>
      )}
      {!history.length && !adding && <Empty>Пока нет записей</Empty>}
      {history.map(item => (
        <article className="panel" key={item.id}>
          <div className="row">
            <strong>{interactionTypes[item.type]}</strong>
            <small>{dateTime(item.createdAt)} · {item.createdByName}</small>
          </div>
          <p className="note">{item.description}</p>
        </article>
      ))}
    </section>
  );
}

export default function Interactions({ data, go, save }) {
  const selected = data.customers.find(c => c.id === data.id);
  return (
    <>
      <header><h1>Взаимодействия</h1></header>
      <label>Клиент
        <select value={data.id ?? ""} onChange={e => go("interactions", Number(e.target.value))}>
          <option value="" disabled>Выберите клиента</option>
          {data.customers.map(c => <option value={c.id} key={c.id}>{c.name} · №{c.id}</option>)}
        </select>
      </label>
      {selected && <History key={selected.id} customer={selected} history={data.history} save={save} />}
      {!data.customers.length && <Empty>Сначала добавьте клиента</Empty>}
    </>
  );
}
