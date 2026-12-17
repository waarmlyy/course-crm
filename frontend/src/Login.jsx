import React, { useState } from "react";
import { ArrowRight } from "lucide-react";
import { api } from "./api";
import { Brand } from "./ui";

export default function Login({ onLogin, message }) {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState(message);

  async function submit(event) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    setBusy(true);
    setError("");
    try {
      const result = await api("/auth/login", null, "POST", {
        email: form.get("email").trim(),
        password: form.get("password")
      });
      const user = await api("/auth/me", result.token);
      onLogin({ user, token: result.token });
    } catch (e) {
      setError(e.message);
    } finally {
      setBusy(false);
    }
  }

  return (
    <div className="login">
      <form className="panel login-card" onSubmit={submit}>
        <Brand />
        <h1>Вход в систему</h1>
        <p>Клиенты, задачи и история общения вашей команды.</p>
        <label>Электронная почта
          <input name="email" type="email" required autoComplete="username" placeholder="name@example.com" />
        </label>
        <label>Пароль
          <input name="password" type="password" required autoComplete="current-password" />
        </label>
        {error && <div role="alert">{error}</div>}
        <button disabled={busy}>{busy ? "Входим…" : "Войти"}<ArrowRight size={18} /></button>
      </form>
    </div>
  );
}
