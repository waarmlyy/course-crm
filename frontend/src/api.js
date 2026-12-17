// Это публичный адрес сервера, а НЕ место для секретов.
const baseUrl = import.meta.env.VITE_API_URL || "http://localhost:5080/api";

export async function api(path, token, method = "GET", data) {
  const headers = {};
  if (token) headers.Authorization = "Bearer " + token;
  if (data) headers["Content-Type"] = "application/json";

  let response;
  try {
    response = await fetch(baseUrl + path, {
      method,
      headers,
      body: JSON.stringify(data)
    });
  } catch {
    throw new Error("Сервер недоступен. Проверьте запуск API и его адрес.");
  }

  // Например, DELETE может вернуть успех без тела (204).
  const text = await response.text();
  let result = null;
  if (text && response.headers.get("content-type")?.includes("json")) {
    result = JSON.parse(text);
  }

  if (!response.ok) {
    let message = result?.message || "Ошибка сервера: " + response.status;
    if (result?.errors) message = Object.values(result.errors).flat().join(" ");
    if (response.status === 401) {
      message = token ? "Сессия истекла. Войдите снова." : "Проверьте почту и пароль.";
    }
    if (response.status === 403) message = "У вас нет доступа к этим данным.";
    const error = new Error(message);
    error.status = response.status;
    throw error;
  }
  return result;
}
