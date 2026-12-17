import React from "react";
import { Layers, Plus } from "lucide-react";

// Слева — значения в API, справа — надписи на экране.
export const customerStatuses = {
  New: "Новый", Contacted: "Есть контакт", Qualified: "Квалифицирован",
  Client: "Клиент", Archived: "В архиве"
};
export const taskStatuses = { New: "Новая", InProgress: "В работе", Completed: "Завершена" };
export const priorities = { Low: "Низкий", Medium: "Средний", High: "Высокий" };
export const interactionTypes = { Call: "Звонок", Meeting: "Встреча", Email: "Письмо", Note: "Заметка" };

export function dateTime(iso) {
  return new Date(iso).toLocaleString("ru-RU", { dateStyle: "short", timeStyle: "short" });
}

export function Brand() {
  return <div className="brand"><Layers size={26} />Контакт <small>CRM</small></div>;
}

export function Options({ labels }) {
  return Object.keys(labels).map(key => (
    <option value={key} key={key}>{labels[key]}</option>
  ));
}

export function ManagerSelect({ users, name, current }) {
  // У старой записи мог остаться неактивный менеджер.
  const available = users.filter(u => u.isActive || u.id === current);
  return (
    <label>Менеджер
      <select name={name} defaultValue={current ?? ""} required>
        <option value="">Выберите менеджера</option>
        {available.map(u => (
          <option value={u.id} key={u.id}>{u.name} · {u.email}{!u.isActive && " (неактивен)"}</option>
        ))}
      </select>
      {!available.length && <small>Сначала добавьте менеджера в разделе «Менеджеры».</small>}
    </label>
  );
}

export function AddButton({ children, onClick }) {
  return <button onClick={onClick}><Plus size={17} />{children}</button>;
}

export function FormButtons({ cancel }) {
  return (
    <div className="actions wide">
      <button type="submit">Сохранить</button>
      <button type="button" className="secondary" onClick={cancel}>Отмена</button>
    </div>
  );
}

export function Empty({ children }) {
  return <p className="panel empty">{children}</p>;
}
