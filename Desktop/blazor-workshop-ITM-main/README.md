# Blazing Pizza — Taller App Web Interactiva

Proyecto base del workshop Blazor (Server + WASM) extendido con:
- Pizzas configurables, carrito persistido y checkout con validación.
- Estado de órdenes en vivo con mapa (Leaflet) que muestra al repartidor.
- PWA: manifest + service worker.
- Notificaciones push: suscripción en checkout y avisos en el ciclo de entrega.
- Componentes templados reutilizables (`TemplatedDialog`, `TemplatedList`).

## Requisitos
- .NET 8 SDK
- Node 18+ (solo si quieres re-instalar assets, ya están incluidos)
- Navegador moderno (Chrome/Edge recomendado para PWA/Push en localhost)

## Ejecución rápida
```bash
dotnet restore
dotnet build
dotnet run --project BlazingPizza
# abre https://localhost:5001 o http://localhost:5000
```

## Autenticación
- Usa Identity (registro/login). Se requiere correo confirmado; en desarrollo basta seguir el link de confirmación que se muestra al registrarse.
- El checkout y las órdenes requieren sesión iniciada.

## Flujo de uso
1. Inicia sesión o regístrate.
2. En **Get Pizza**, elige una pizza; se abre un diálogo de configuración (usa `TemplatedDialog`).
3. Ajusta tamaño/toppings, agrega al carrito. El carrito persiste aunque navegues a otra página.
4. En **My Orders**, ves tus pedidos con la lista templada (`TemplatedList`).
5. En **Checkout**, completa la dirección. Aquí se solicita permiso de notificaciones push.
6. Al colocar el pedido, se redirige a `/myorders/{id}`. El estado progresa de *Preparing* a *Out for delivery* y *Delivered* con poll cada 4 s y muestra el mapa.

## Mapa en Order Details
- Componente `<Map Zoom=\"13\" Markers=\"orderWithStatus.MapMarkers\" />` (Leaflet) en `BlazingPizza/Components/Pages/OrderDetails.razor`.
- JS en `_content/BlazingPizza.ComponentsLibrary/deliveryMap.js`.
- CSS de Leaflet incluido en `App.razor`.

## PWA
- `wwwroot/manifest.json` y `<link rel=\"manifest\">` en `App.razor`.
- `wwwroot/service-worker.js` registrado en `App.razor`.
- Para actualizar SW tras cambios, usa DevTools → Application → Service Workers → Update/Unregister.

## Notificaciones push
- JS: `_content/BlazingPizza.ComponentsLibrary/pushNotifications.js`.
- Suscripción: `Checkout.razor` (`RequestNotificationSubscriptionAsync` invoca `blazorPushNotifications.requestSubscription`).
- Backend: `OrdersController.TrackAndSendNotificationsAsync` envía notificaciones (WebPush) con llaves VAPID de ejemplo; cámbialas para producción tanto en C# como en `pushNotifications.js`.
- El service worker muestra y abre la URL del pedido en `notificationclick`.

## Componentes templados
- `BlazingPizza.ComponentsLibrary/TemplatedDialog.razor`: diálogo genérico con `Show` + `ChildContent`.
- `BlazingPizza.ComponentsLibrary/TemplatedList.razor`: lista genérica con `Loader`, `Loading`, `Empty`, `Item`, `ListGroupClass`.
- Uso: `Index` (diálogo de configuración) y `MyOrders` (listado de órdenes).

## Persistencia de estado de carrito
- `OrderState` guarda el pedido actual y lo sincroniza con `localStorage` (interop en `localStorage.js`).
- Evita perder el carrito al navegar.

## Problemas conocidos / tips
- Si ves el banner “An unhandled error has occurred” en `/myorders/{id}`, revisa la consola del navegador y los logs del servidor; la carga inicial ahora está envuelta en `try/catch` para no romper el circuito.
- El `service-worker.js` muestra un `alert` al hacer clic en la notificación; elimínalo si no lo deseas.
- Las claves VAPID son de demo; reemplázalas antes de producción.

## Despliegue
1. Ajusta `appsettings.json` y la cadena de conexión si no usas SQLite local.
2. Usa `dotnet publish -c Release` y sirve la app detrás de HTTPS para push/PWA.

## Para subir a tu repo (ejemplo)
```bash
git add .
git commit -m "PWA, push notifications, mapa y componentes templados"
git remote add origin https://github.com/ziuvar/Blazor-Taller-de-App-Web-Interactiva-Ziuvar-R---Laura-E.git
git push -u origin main
```
