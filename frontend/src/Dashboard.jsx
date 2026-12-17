import React from "react";
import { ArrowUpRight, UsersRound, UserPlus, ListTodo, CircleCheck, AlarmClock, MessagesSquare } from "lucide-react";
import { Empty } from "./ui";

export default function Dashboard({ stats, admin, go }) {
  const cards = [
    { label: "Всего клиентов", value: stats.totalCustomers, icon: UsersRound, page: "customers" },
    { label: "Новых клиентов", value: stats.newCustomers, icon: UserPlus, page: "customers" },
    { label: "Взаимодействий", value: stats.totalInteractions, icon: MessagesSquare, page: "interactions" },
    { label: "Активных задач", value: stats.activeTasks, icon: ListTodo, page: "tasks" },
    { label: "Завершено задач", value: stats.completedTasks, icon: CircleCheck, page: "tasks" },
    { label: "Просрочено задач", value: stats.overdueTasks, icon: AlarmClock, page: "tasks" }
  ];
  return (
    <>
      <header>
        <div><h1>Обзор</h1><p>{admin ? "Показатели всей команды" : "Ваши показатели"}</p></div>
        <span className="date">{new Date().toLocaleDateString("ru-RU", { dateStyle: "long" })}</span>
      </header>
      <div className="metrics">
        {cards.map(card => (
          <button key={card.label} className="panel metric" onClick={() => go(card.page)}>
            <span className="metric-icon"><card.icon size={20} /></span>
            <ArrowUpRight size={17} />
            <strong>{card.value}</strong>
            <span>{card.label}</span>
          </button>
        ))}
      </div>

      {admin && (
        <section>
          <div className="row">
            <h2>Команда · активных менеджеров: {stats.activeManagers}</h2>
            <button className="link" onClick={() => go("users")}>Управление <ArrowUpRight size={16} /></button>
          </div>
          {stats.managers.length === 0 ? (
            <Empty>Добавьте первого менеджера, чтобы назначать клиентов и задачи.</Empty>
          ) : (
            <div className="panel table-wrap">
              <table>
                <thead><tr><th>Менеджер</th><th>Клиентов</th><th>Задач</th></tr></thead>
                <tbody>
                  {stats.managers.map(manager => (
                    <tr key={manager.id}>
                      <td>{manager.name}</td>
                      <td>{manager.customerCount}</td>
                      <td>{manager.taskCount}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </section>
      )}
    </>
  );
}
