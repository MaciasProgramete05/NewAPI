# ShoeStoreApi

Proyecto demo: API REST en .NET para una tienda de zapatos (InMemory EF Core).

Problema conocido en este equipo
- En algunas sesiones de PowerShell el usuario ha visto el error:
  "GC: PER_HEAP_ISOLATED data members initialization failed\nGC heap initialization failed with error 0x80004005\nFailed to create CoreCLR, HRESULT: 0x80004005"
- Este proyecto funciona correctamente si inicias PowerShell sin cargar el perfil (`-NoProfile`). Para evitar el problema mientras investigas la causa del fallo global, las instrucciones siguientes usan `-NoProfile`.

Comandos básicos

1) Ejecutar la API (PowerShell sin perfil)
```powershell
powershell -NoProfile -Command "dotnet run --project \"${PWD}\ShoeStoreApi.csproj\" --urls http://localhost:5000"
```

2) Probar endpoints
- Swagger: http://localhost:5000/swagger
- Lista productos: http://localhost:5000/api/products

Filtrado y nuevas rutas útiles
- Filtrar por marca: /api/products?brand=Acme
- Filtrar por talla: /api/products?size=42
- Rango de precio: /api/products?minPrice=50&maxPrice=100
- Mostrar sólo en stock: /api/products?inStock=true
- Buscar por nombre: /api/products?search=sneaker
- Filtrar por categoría: /api/products?categoryId=1
- Paginación: /api/products?pageNumber=2&pageSize=20

Ajustar stock (PATCH)
- Incrementar o decrecer stock por delta (body -> integer, puede ser negativo):
  - PATCH /api/products/{id}/adjust-stock
  - Body: -5  (resta 5 unidades)

Ejemplos con curl
- Obtener productos en stock y marca "Acme":
```bash
curl "http://localhost:5000/api/products?brand=Acme&inStock=true"
```
- Ajustar stock (sumar 3 unidades al producto 1):
```bash
curl -X PATCH -H "Content-Type: application/json" -d "3" http://localhost:5000/api/products/1/adjust-stock -v
```

Diagnóstico y nota de seguridad
- Si `powershell -NoProfile` soluciona el problema, el fallo viene de un script/variable/carga que se ejecuta al iniciar PowerShell. Puedes revisar los perfiles de PowerShell (ver `echo $PROFILE`) y los ficheros en las rutas mostradas. Otra causa posible son variables de entorno globales (COMPlus_*, DOTNET_*). Revisar esas variables antes de eliminarlas.

Workarounds incluidos en este workspace
- `run.ps1` — arranca la API con `-NoProfile` para evitar el fallo de CoreCLR en el perfil.
- `.vscode/settings.json` — configura el terminal integrado de VS Code para iniciar PowerShell con `-NoProfile` (opcional, recomendado si usas VS Code).

Siguiente paso recomendado
- Investigar tu(s) profile(s) de PowerShell o cualquier script que se ejecute al iniciar (archivos en `C:\Users\<tu_usuario>\Documents\WindowsPowerShell\` o en rutas AllUsers). Si quieres, puedo ayudarte a revisar y limpiar el perfil.
