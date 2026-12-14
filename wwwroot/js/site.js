document.addEventListener("DOMContentLoaded", () => {
  document.querySelectorAll("table[id^='table-']").forEach((t) => new DataTable(t));
  if (window.signalR) {
    const connection = new signalR.HubConnectionBuilder().withUrl("/hubs/stock").build();
    connection.on("LowStockAlert", (message) => alert(message));
    connection.start().catch(() => {});
  }
});
