# BlazingPizza – Estado actual y PWA/Notificaciones

## Qué está hecho
- App híbrida Blazor (Server + WASM) con autenticación Identity y órdenes persistidas en `pizza.db`.
- Interop JS para mapa de reparto usando Leaflet (`deliveryMap.js`) y componente `<Map />` desde `BlazingPizza.ComponentsLibrary`.
- PWA básico: `manifest.json`, `service-worker.js` registrado en `App.razor`.
- Push notifications: `pushNotifications.js` pide suscripción en checkout y el servidor envía avisos durante el ciclo de entrega.
- Componentes templados reutilizables (`TemplatedDialog`, `TemplatedList`) para el diálogo de configuración y la lista de órdenes.

## Cómo probar
1. `dotnet build` (ya pasa). Ejecuta la app (`dotnet run --project BlazingPizza`).
2. Regístrate/inicia sesión. Añade pizzas y navega a **Checkout**.
3. El navegador pedirá permiso de notificaciones (solo en HTTPS/localhost). Acepta.
4. Coloca un pedido; se redirige a `myorders/{id}`. El estado debería pasar de *Preparing* a *Out for delivery* y *Delivered* sin recargar.
5. Debes ver el mapa en Order Details; si no, revisa la consola por errores de JS.

## Notas/limitaciones
- Las claves VAPID de ejemplo están en `OrdersController.SendNotificationAsync` y `pushNotifications.js`; cámbialas antes de producción.
- El `service-worker.js` actual muestra un `alert` en `notificationclick`; quítalo si no lo necesitas.
- Si el detalle de orden muestra error amarillo, revisa logs del servidor; envolvimos la carga inicial en `try/catch` para evitar caída de circuito.

## Para subir a tu repo
No se ha hecho push remoto desde este entorno. Para publicar en tu repositorio:
```bash
git add .
git commit -m "PWA, notificaciones push y componentes templados"
git remote add origin https://github.com/ziuvar/Blazor-Taller-de-App-Web-Interactiva-Ziuvar-R---Laura-E.git
git push -u origin main   # o la rama que corresponda
```
