# Proyecto Gestión de Inventario 
> *Aplicación ASP.NET Core con SQL Server, CQRS, MediatR y Dapper.*

---

### **Hecho con:**
**ASP.NET Core 8** + **SQL Server**  
**Patrón de diseño CQRS / MediatR**  
**Dapper como micro ORM**

---

### **Archivo de script para la creación de Base de Datos:**
<img width="355" height="193" alt="image" src="https://github.com/user-attachments/assets/2b9c3210-c2c8-4db7-99e4-61e1fddbda7a" />

---

### **Ubicación del string de conexión para DB:**
📂 `appsettings.json`  
```json
"ConnectionStrings": {
  "SqlServerConnection": "Server=MI_SERVIDOR;Database=MiBaseDeDatos;Trusted_Connection=True;"
}
