import React, { useEffect, useState } from "react";
import { LayoutDashboard, UsersRound, ListChecks, MessagesSquare, UserCog, LogOut } from "lucide-react";
import { api } from "./api";
import { Brand } from "./ui";
import Login from "./Login";
import Dashboard from "./Dashboard";
import Customers, { CustomerDetails } from "./Customers";
import Tasks from "./Tasks";
import Interactions from "./Interactions";
import Users from "./Users";

const menu = [
  { id: "dashboard", title: "Обзор", icon: LayoutDashboard },
  { id: "customers", title: "Клиенты", icon: UsersRound },
  { id: "tasks", title: "Задачи", icon: ListChecks },
  { id: "interactions", title: "Взаимодействия", icon: MessagesSquare },
  { id: "users", title: "Менеджеры", icon: UserCog }
];

export default function App() {
  // Токен живёт только в памяти этой вкладки. После перезагрузки нужен новый вход.
  const [session, setSession] = useState(null);
  const [message, setMessage] = useState("");

  function logout(reason = "") {
    setSession(null);
    setMessage(reason);
  }

  if (!session) return <Login onLogin={setSession} message={message} />;
  return <Workspace session={session} logout={logout} />;
}

function Workspace({ session, logout }) {
  const { user, token } = session;
  const admin = user.role === "Admin";
  const [data, setData] = useState(null);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  function showError(e) {
    if (e.status === 401) logout(e.message);
    else setError(e.message);
  }

  // В каждом разделе запрашиваем только нужные ему данные.
  async function openPage(page, id = null) {
    setBusy(true);
    setError("");
    try {
      const next = { page, id, users: [] };
      if (page === "dashboard") next.stats = await api("/statistics", token);
      if (page === "customers" || page === "tasks" || page === "interactions") {
        next.customers = await api("/customers", token);
      }
      if (admin && (page === "users" || page === "customers" || page === "tasks")) {
        next.users = await api("/users", token);
      }
      if (page === "tasks") next.tasks = await api("/tasks", token);
      if (page === "details") {
        next.customer = await api("/customers/" + id, token);
        next.tasks = await api("/tasks?customerId=" + id, token);
      }
      if (id && (page === "details" || page === "interactions")) {
        next.history = await api("/customers/" + id + "/interactions", token);
      }
      setData(next);
    } catch (e) {
      showError(e);
    } finally {
      setBusy(false);
    }
  }

  useEffect(() => { openPage("dashboard"); }, []);

  // После записи заново читаем раздел. Если запись отклонена, оставляем форму открытой.
  async function save(path, method, values) {
    setBusy(true);
    setError("");
    try {
      await api(path, token, method, values);
      await openPage(data.page, data.id);
      return true;
    } catch (e) {
      showError(e);
      return false;
    } finally {
      setBusy(false);
    }
  }

  const page = data?.page;
  const active = page === "details" ? "customers" : page;
  const links = menu.filter(link => admin || link.id !== "users");

  return (
    <div className="workspace">
      <aside>
        <Brand />
        <nav aria-label="Разделы CRM">
          {links.map(link => (
            <button key={link.id} aria-current={active === link.id ? "page" : undefined}
              disabled={busy} onClick={() => openPage(link.id)}>
              <link.icon size={19} />{link.title}
            </button>
          ))}
        </nav>
        <div className="account">
          <div><strong>{user.name}</strong><small>{admin ? "Администратор" : "Менеджер"}</small></div>
          <button title="Выйти" aria-label="Выйти" onClick={() => logout()}><LogOut size={18} /></button>
        </div>
      </aside>

      <main>
        {busy && <div role="status">Загрузка…</div>}
        {error && <div role="alert">{error}</div>}
        <div className="content" inert={busy}>
          {!data && !busy && <button onClick={() => openPage("dashboard")}>Повторить загрузку</button>}
          {page === "dashboard" && <Dashboard stats={data.stats} admin={admin} go={openPage} />}
          {page === "customers" && <Customers data={data} admin={admin} go={openPage} save={save} />}
          {page === "details" && <CustomerDetails data={data} go={openPage} save={save} />}
          {page === "tasks" && <Tasks data={data} admin={admin} save={save} go={openPage} />}
          {page === "interactions" && <Interactions data={data} go={openPage} save={save} />}
          {page === "users" && admin && <Users users={data.users} save={save} />}
        </div>
      </main>
    </div>
  );
}
