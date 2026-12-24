## SQL скрипт
```sql
create table if not exists role (
	id int generated always as identity primary key,
	name text not null 
);

create table if not exists worker (
	id int generated always as identity primary key,
		role int not null references role(id),
	email text not null unique,
	phone text not null unique,
	password text not null,
	first_name text not null,
	last_name text not null,
	second_name text,
	is_active bool default true,
	created_at date default current_date
);

create table if not exists workshop (
	id int generated always as identity primary key,
		master int not null references worker(id),
	name text not null 
);

create table if not exists specialty (
	id int generated always as identity primary key,
	name text not null 
);

create table if not exists brigade (
	id int generated always as identity primary key,
		specialty int not null references specialty(id),
		workshop int not null references workshop(id),
	name text not null,
	code text not null 
);

create table if not exists brigade_worker (
	brigade int not null references brigade(id) on delete cascade,
	worker int not null references worker(id) on delete cascade,
	primary key (brigade, worker)
);

create table if not exists unit (
	id int generated always as identity primary key,
	name text not null 
);

create table if not exists supplier (
	id int generated always as identity primary key,
	name text not null 
);

create table if not exists equipment_type (
	id int generated always as identity primary key,
		warranty_unit int not null references unit(id),
	name text not null,
	model text not null,
	warranty int not null
);

create table if not exists equipment (
	id int generated always as identity primary key,
		type int references equipment_type(id),
		workshop int not null references workshop(id),
		supplier int references supplier(id),
	inventory_num text not null unique,
	serial_num text,
	status text not null check (status in ('в работе','в ремонте', 'в простое', 'выведено из эксплуатации')),
	tech_pass text,
	commission date not null,
	operation_start date,
	decommission date,
	constraint chk_equip_operation_start check (commission <= operation_start and operation_start <= current_date),
	constraint chk_equip_decommis check (decommission > commission)
);
create table if not exists maintenance_type (
	id int generated always as identity primary key,
		periodicity_unit int not null references unit(id),
	code text not null unique,
	name text,
	description text,
	periodicity int,
	shutdown_required bool default false,
	is_active bool default true
);

create table if not exists maintenance_duration (
	id int generated always as identity primary key,
		maintenance_type int not null references maintenance_type(id),
		equipment_type int not null references equipment_type(id) on delete cascade,
	min_duration numeric(10,2) not null,
	max_duration numeric(10,2) not null
);

create table if not exists work_order (
	id int generated always as identity primary key,
		maintenance_type int not null references maintenance_type(id),
		equipment int not null references equipment(id) on delete restrict,
		created_by int references worker(id),
		workshop int references workshop(id),
		brigade int references brigade(id),
	code text unique,
	type text default 'текущая',
	priority text check (priority in ('низкий', 'средний', 'высокий', 'критический')),
	description text,
	reason text,
	status text default 'создана' check (status in ('создана', 'назначена', 'в работе', 'ожидает материалов', 'выполнена', 'закрыта', 'отменена')),
	created_at timestamp with time zone default current_timestamp,
	planned_start date not null,
	planned_end date not null,
	actual_start timestamp with time zone,
	actual_end timestamp with time zone,
	downtime_hours numeric(10,2) generated always as (extract(epoch from(actual_end - actual_start))/3600),
	report text,
	constraint chk_planned_wo_dates check (created_at::date <= planned_start and planned_start < planned_end),
	constraint chk_actual_wo_dates check (created_at <= actual_start and actual_start < actual_end)
);

create table if not exists maintenance_schedule (
	id int generated always as identity primary key,
		maintenance_type int not null references maintenance_type(id),
		equipment int not null references equipment(id) on delete restrict,
		brigade int references brigade(id),
		work_order int references work_order(id),
	status text default 'запланировано',
	planned_date date not null
);

create table if not exists material (
	id int generated always as identity primary key,
		unit int not null references unit(id),
		supplier int not null references supplier(id),
	code text not null unique,
	name text,
	current_quantity numeric(10,2),
	min_quantity numeric(10,2),
	location text,
	price numeric(10,2)
);

create table if not exists material_writeoffs (
	id int generated always as identity primary key,
		material int not null references material(id),
		work_order int not null references work_order(id) on delete cascade,
		created_by int references worker(id),
	quantity numeric(10,2) not null,
	price numeric(10,2) not null,
	created_at date default current_date
);

create table if not exists audit_log (
	id int generated always as identity primary key,
		created_by int not null references worker(id),
	entity_type text not null,
	entity_id int not null,
	column_name text not null,
	old_value text,
	new_value text,
	action text not null,
	created_at timestamp with time zone default current_timestamp
);
```
## Sql триггеры и функции
```sql

```
#### dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=toire;Username=postgres;Password=123" npgsql.EntityFrameworkCore.PostgreSQL --output-dir Models --context-dir Data --context  ToirContext --force
## program.cs
```c#
var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ToirContext>(o => o.UseNpgsql(conn));

builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower);

builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
var app = builder.Build();

app.MapOpenApi();
app.MapEquipment();
app.MapWorkOrder();
app.MapSchedule();
app.MapMainTypes();

app.Run();
```
---
## appset.json 
```
"ConnectionStrings": {
    "DefaultCOnnection": "Host=localhost;Port=5432;Database=toire;Username=postgres;Password=123"
  },
```
---
## api.cs
```c#
namespace Shared;

public record Api<T>(bool Success, T? Data, string Message, string? ErrorCode = null)
{ 
    public static Api<T> Ok(T data, string message = "Успех") => new (true, data, message);
    public static Api<T> Fail(string message, string erCode) => new (false, default, message, erCode);
}
```
## dto.cs
```c#
namespace Shared;

//оборудование
public record EquipmentQuery(int? WorkshopId, string? Status, string? Search, int PageSize = 3, int Page = 1);
public record EquipmentResponse(int Id, string InventoryNumber, string Status, int? TypeId, int WorkshopId, DateOnly ComDate, DateOnly? OpStart);
public record EquipmentDetailedResponse(EquipmentResponse Info, List<History> Histories, List<WorkOrderResponse> WorkOrders);
public record EquipmentRequest(string InventoryNumber, string Status, int WorkshopId, DateOnly ComDate, DateOnly? OpStart);

//заявки
public record WorkOrderQuery(int? WorkshopId, string? Status, string? Priority, DateOnly? StartDate, DateOnly? EndDate, int PageSize = 3, int Page = 1);
public record WorkOrderResponse(int Id, int EquipmentId, int? WorkshopId, string? Status, string? Type, string? Priority, DateOnly PlannedStart, DateOnly PlannedEnd);
public record WorkOrderDetailedResponse( WorkOrderResponse Info, List<History> Statuses, List<MaterialResponse> Materials);
public record WorkOrderRequest(int EquipmentId, int MaintenanceType, string Type, string Description, string Priority, string Status, string? Reason, DateOnly PlannedStart, DateOnly PlannedEnd);
public record WorkOrderCompleteRequest(List<MaterialRequest> Materials, string Report);

//виды ТО
public record TypeDetailedResponse(TypeResponse Info, string? Description, string Periodicity, bool? RequiresShutdown, List<DurationResponse> Durations);
public record TypeResponse(int Id, string Name, string Code, bool? IsActive);
public record TypeRequest(string Code, int Periodicity, int UnitId, bool? RequiresShutdown);
public record DurationResponse(int Id, int EquipmentTypeId, decimal MinDuration);

//график ТО
public record ScheduleResponse(int Id, string Status, int EquipmentId, int WorkshopId, int TypeId, DateOnly PlannedDate, int? BrigadeId);
public record ScheduleRequest(string Status, int EquipmentId, int TypeId, DateOnly PlannedDate, int? BrigadeId);

//вспомогательные
public record MaterialResponse(int Id, string Name, string Location, decimal Quantity);
public record MaterialRequest(int MaterialId, decimal Quantity);
public record History(DateTime? Date, string? Status);
public record CreatedResponse(int id);
```
## ApiResponse.cs
```c#
namespace ToirApi.Common;

public static class Api
{
    public static IResult Ok<T>(T data, string msg = "Успех") => Results.Ok(Api<T>.Ok(data, msg));
    public static IResult Created<T>(T data, string msg = "Создано") => Results.Json(Api<T>.Ok(data, msg), statusCode: 201);
    
    private static IResult Fail(int status, string msg, string erCode) => Results.Json(Api<object?>.Fail(msg, erCode), statusCode: status);
    
    public static IResult Bad( string msg, string erCode = "BAD_REQUEST") => Fail(400, msg, erCode);
    public static IResult Unauthorized( string msg, string erCode = "UNAUTHORIZED") => Fail(401, msg, erCode);
    public static IResult Forbidden( string msg = "Недостаточно прав", string erCode = "FORBIDDEN") => Fail(403, msg, erCode);
    public static IResult NotFound( string msg = "Данные не найдены", string erCode = "NOT_FOUND") => Fail(404, msg, erCode);
    public static IResult Conflict( string msg, string erCode = "CONFLICT") => Fail(409, msg, erCode);
    public static IResult Error(string msg = "Внутренняя ошибка сервера", string erCode = "INTERNAL_ERROR") => Fail(500, msg, erCode);
}
```
## GlobalExceptionHandler.cs
```c#
namespace ToirApi.Common;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is BadHttpRequestException badRequest)
        {
            var msg = badRequest.InnerException is JsonException jsonEx
                ? $"Ошибка формата в поле '{jsonEx.Path}': некорректное значение."
                : "Некорректный формат тела запроса.";
            await Api.Bad(msg, "INVALID_JSON").ExecuteAsync(context);
            return true;
        }
        _logger.LogError(exception, "Необработанное исключение: {Message}", exception.Message);
        await Api.Error("Внутренняя ошибка сервера.").ExecuteAsync(context);
        return true;
    }
}
```
## Equipments.cs
```c#
namespace ToirApi.Features;

public static class Equipments
{
    public static IEndpointRouteBuilder MapEquipment(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/equipment").WithTags("Equipments");

        g.MapGet("/", GetAll);
        g.MapGet("/{id:int}", GetById);
        g.MapPost("/", Create);
        g.MapPut("/{id:int}", Put);
        g.MapDelete("/{id:int}", Delete);
        
        return app;
    }

    private static async Task<IResult> GetAll([AsParameters] EquipmentQuery q, ToirContext db)
    {
        IQueryable<Equipment> e = db.Equipment.AsNoTracking().Include(x => x.TypeNavigation);
        
        if (q.WorkshopId.HasValue)
            e = e.Where(w => w.Workshop == q.WorkshopId);
        
        if (!string.IsNullOrWhiteSpace(q.Status))
            e = e.Where(w => w.Status == q.Status);

        if (!string.IsNullOrWhiteSpace(q.Search))
            e = e.Where(w => w.InventoryNum.Contains(q.Search) || w.TypeNavigation.Model.Contains(q.Search));

        var list = await e
            .OrderBy(x => x.Id)
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(x => new EquipmentResponse(x.Id,
                x.InventoryNum,
                x.Status,
                x.Type,
                x.Workshop,
                x.Commission,
                x.OperationStart)).ToListAsync();
        
        return Api.Ok(list);
    }

    private static async Task<IResult> GetById(int id, ToirContext db)
    {
        var x = await db.Equipment.AsNoTracking().Include(x => x.WorkOrders).FirstOrDefaultAsync(x => x.Id == id);
        if (x is null) return Api.NotFound();

        var statuses = await db.AuditLogs.AsNoTracking()
            .Where(e => e.EntityType == "equipment" && e.EntityId == e.Id && e.ColumnName == "status")
            .Select(e => new History(e.CreatedAt, e.NewValue)).ToListAsync();

        var equip = new EquipmentResponse(x.Id,
            x.InventoryNum,
            x.Status,
            x.Type,
            x.Workshop,
            x.Commission,
            x.OperationStart);
        return Api.Ok(new EquipmentDetailedResponse( equip, statuses, x.WorkOrders.Select(w => new WorkOrderResponse( w.Id, w.Equipment, w.Workshop, w.Status, w.Type, w.Priority, w.PlannedStart, w.PlannedEnd)).ToList()));
    }

    private static async Task<IResult> Create(EquipmentRequest r, ToirContext db)
    {
        if (await db.Equipment.AnyAsync(e => e.InventoryNum == r.InventoryNumber))
            return Api.Conflict("инвентарный номер должен быть уникальным");

        if (!await db.Workshops.AnyAsync(w => w.Id == r.WorkshopId))
            return Api.Bad($"Цех {r.WorkshopId} не найден");

        if (r.OpStart.HasValue && r.OpStart < r.ComDate)
            return Api.Bad("Дата ввода в эксплуатацию не может быть позже даты ввода в работу");
        
        var equip = new Equipment
        {
            Workshop = r.WorkshopId,
            InventoryNum = r.InventoryNumber,
            Status = r.Status,
            Commission = r.ComDate, 
            OperationStart = r.OpStart
        };

        try
        {
            db.Equipment.Add(equip);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) 
        {
            return Api.Bad(ex.Message);
        }
        
        return Api.Created(new {equip.Id}); 
    }
    private static async Task<IResult> Put(int id, EquipmentRequest r, ToirContext db)
    {
        var e = await db.Equipment.FindAsync(id);
        if (e is null) return Api.NotFound();
        e.Status = r.Status;
        e.OperationStart = r.OpStart;
        
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            return Api.Bad(ex.Message);
        }
        
        return Api.Ok("Обновлено");
    }
    private static async Task<IResult> Delete(int id, ToirContext db)
    {
        var equip = await db.Equipment.FindAsync(id);
        if (equip is null) return Api.NotFound();

        var orders = await db.WorkOrders.AnyAsync(w => w.Equipment == id && w.Status != "выполнено");
        var records = await db.MaintenanceSchedules.AnyAsync(w => w.Equipment == id && w.Status != "закрыто");

        if (orders || records) return Api.Conflict("нельзя удалить");

        equip.Status = "выведено из эксплуатации";
        equip.Decommission = DateOnly.FromDateTime(DateTime.UtcNow);
        
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            return Api.Bad(ex.Message);
        }
        
        return Api.Ok("выведено");
    }
}
```
## WorkOrders.cs
Копия equipments.cs +-
```c#
namespace ToirApi.Features;

public static class WorkOrders
{
    public static IEndpointRouteBuilder MapWorkOrder(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/work-orders").WithTags("WorkOrders");

        g.MapGet("/", GetAll);
        g.MapGet("/{id:int}", GetById);
        g.MapPost("/", Create);
        g.MapPost("/{id:int}", Put);
        g.MapPost("/{id:int}/complete", Complete);
        g.MapPost("/{id:int}/close", Close);
        
        return app;
    }

    private static async Task<IResult> GetAll([AsParameters] WorkOrderQuery q, ToirContext db)
    {
        IQueryable<WorkOrder> e = db.WorkOrders.AsNoTracking();
        
        if (q.WorkshopId.HasValue)
            e = e.Where(w => w.Workshop == q.WorkshopId);
        
        if (!string.IsNullOrWhiteSpace(q.Status))
            e = e.Where(w => w.Status == q.Status);

        if (!string.IsNullOrWhiteSpace(q.Priority))
            e = e.Where(w => w.Priority == q.Priority);
        
        if (q.StartDate.HasValue) e = e.Where(w => w.PlannedStart >= q.StartDate);
        if (q.EndDate.HasValue) e = e.Where(w => w.PlannedEnd <= q.EndDate);

        var list = await e
            .OrderBy(x => x.Id)
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(x => new WorkOrderResponse(
                x.Id,
                x.Equipment,
                x.Workshop,
                x.Status,
                x.Type,
                x.Priority,
                x.PlannedStart,
                x.PlannedEnd)).ToListAsync();
        
        return Api.Ok(list);
    }

    private static async Task<IResult> GetById(int id, ToirContext db)
    {
        var x = await db.WorkOrders.AsNoTracking().Include(x => x.MaterialWriteoffs).ThenInclude(x => x.MaterialNavigation)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (x is null) return Api.NotFound();

        var statuses = await db.AuditLogs.AsNoTracking()
            .Where(e => e.EntityType == "work_order" && e.EntityId == e.Id && e.ColumnName == "status")
            .Select(e => new History(e.CreatedAt, e.NewValue)).ToListAsync();

        var record = new WorkOrderResponse(
            x.Id,
            x.Equipment,
            x.Workshop,
            x.Status,
            x.Type,
            x.Priority,
            x.PlannedStart,
            x.PlannedEnd);
        return Api.Ok(new WorkOrderDetailedResponse( record, statuses, x.MaterialWriteoffs.Select(w => new MaterialResponse( w.Id, w.MaterialNavigation.Name ?? $"{w.Id}", w.MaterialNavigation.Location ?? "цех", w.Quantity)).ToList()));
    }

    public static async Task<IResult> Create(WorkOrderRequest r, ToirContext db)
    {
        if (r.Type == "аварийная" && string.IsNullOrWhiteSpace(r.Reason))
            return Api.Bad("Причина обязательна для аварийной заявки");
        var equipment = await db.Equipment.FirstOrDefaultAsync(e => e.Id == r.EquipmentId);
        if (equipment is null) return Api.NotFound("Оборудование не найдено");
        var code = await GetNextNum(db);
        var order = new WorkOrder
        {
            Code = code,
            Equipment = r.EquipmentId,
            MaintenanceType = r.MaintenanceType,
            Type = r.Type,
            Description = r.Description,
            Priority = r.Priority,
            PlannedStart = r.PlannedStart,
            PlannedEnd = r.PlannedEnd,
            Reason = r.Reason,
            Status = "создана"
        };

        try
        {
            db.WorkOrders.Add(order);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException) 
        {
            return Api.Bad("не удалось");
        }
        
        return Api.Created(new CreatedResponse (order.Id)); 
    }
    private static async Task<IResult> Put(int id, int brigadeId, ToirContext db)
    {
        var e = await db.WorkOrders.FindAsync(id);
        if (e is null) return Api.NotFound();
        if (!await db.Brigades.AnyAsync(b => b.Id == brigadeId)) return Api.NotFound("Бригада не найдена");
        var brigadeCheck = await db.WorkOrders.AsNoTracking().AnyAsync(w
            => w.Brigade == brigadeId &&
               w.Id != e.Id &&
               (w.Status == "назначена" || w.Status == "в работе") &&
               w.PlannedStart < e.PlannedEnd &&
               w.PlannedEnd > e.PlannedStart);

        if (brigadeCheck) return Api.Conflict("Бригада заняты на другой заявке в планируемый период");
        e.Brigade = brigadeId;
        e.Status = "назначена";
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            return Api.Bad("Не удалось назначить бригаду.");
        }
        
        return Api.Ok("Обновлено");
    }
    private static async Task<IResult> Complete(int id, WorkOrderCompleteRequest r, ToirContext db)
    {
        var order = await db.WorkOrders.FindAsync(id);
        if (order is null) return Api.NotFound();
        
        foreach (var material in r.Materials)
        {
            var mat = await db.Materials.FindAsync(material.MaterialId);
            if (mat == null || mat.CurrentQuantity < material.Quantity)
                return Api.Bad($"Недостаточно {mat.Name}");
            mat.CurrentQuantity -= material.Quantity;
            db.MaterialWriteoffs.Add(new MaterialWriteoff
            {
                WorkOrder = id,
                Material = material.MaterialId,
                Quantity = material.Quantity,
                Price = mat.Price.Value
            });
        }

        order.Status = "выполнена";
        order.ActualEnd = DateTime.UtcNow;
        order.Report = r.Report;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Api.Bad("не удалось");
        }

        return Api.Ok(new { order.Id });
    }
    private static async Task<IResult> Close(int id, ToirContext db)
    {
        var order = await db.WorkOrders.FindAsync(id);
        if (order is null) return Api.NotFound();
        if (order.Status == "выполнена")
        {
            order.Status = "закрыта";
            await db.SaveChangesAsync();
            return Api.Ok(new { order.Id });
        }
        return Api.Conflict("Нельзя закрыть невыполненную заявку");
    }
    private static async Task<string> GetNextNum(ToirContext db)
    {
        var year = DateTime.Now.Year;
        var lastCode = await db.WorkOrders.Where(w => w.Code.Contains($"{year}"))
            .Select(w => w.Code)
            .MaxAsync();

        var next = lastCode != null
            ? int.Parse(lastCode.Split('-').Last()) + 1
            : 1;

        return $"Z-{year}-{next:D4}";
    }
}
```
## MaintenanceTypes.cs
```c#
namespace ToirApi.Features;

public static class MaintenanceTypes
{
    public static IEndpointRouteBuilder MapMainTypes(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/maintenance-types").WithTags("MaintenanceType");

        g.MapGet("/", async (ToirContext db) => Api.Ok(await
            db.MaintenanceTypes.AsNoTracking()
            .Select(m => new TypeResponse(m.Id, m.Name, m.Code, m.IsActive)).ToListAsync()));
        g.MapPost("/", Create);
        g.MapPut("/{id:int}", Update);
        g.MapDelete("/{id:int}/deactivate", Delete);
        return app;
    }
    private static async Task<IResult> Create(TypeRequest r, ToirContext db)
    {
        var type = new MaintenanceType
        {
            Code = r.Code,
            Periodicity = 2,
            PeriodicityUnit = 1
        };
        try
        {
            db.MaintenanceTypes.Add(type);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Api.Bad("Не удалось создать тип ТО, проверьте введенные данные.");
        }
        return Api.Created(new { type.Id });
    }
    private static async Task<IResult> Update(int id, TypeRequest r, ToirContext db)
    {
        var type = await db.MaintenanceTypes.FindAsync(id);
        if (type is null)return Api.NotFound();
        if (!await db.Units.AnyAsync(b => b.Id == r.UnitId)) return Api.NotFound("Единица измерения не найдена");
        type.Code = r.Code;
        type.Periodicity = r.Periodicity;
        type.PeriodicityUnit = r.UnitId;
        type.ShutdownRequired = r.RequiresShutdown;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Api.Bad("Не удалось изменить тип ТО");
        }
        return Api.Ok("Обновлено");
    }
    private static async Task<IResult> Delete(int id, ToirContext db)
    {
        var type = await db.MaintenanceTypes.FindAsync(id);
        if (type is null)
            return Api.NotFound();

        if (await db.MaintenanceSchedules.AnyAsync(s => s.MaintenanceType == id && (s.Status == "запланировано" || s.Status == "назначено")))
            return Api.Conflict("нельзя деактивировать");

        type.IsActive = false;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Api.Bad("Не удалось деактивировать тип ТО");
        }
        return Api.Ok("деактивировано");
    }
}
```
## Schedule.cs
```c#
namespace ToirApi.Features;

public static class Schedule
{
    public static IEndpointRouteBuilder MapSchedule(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/schedule").WithTags("Schedule").RequireAuthorization();

        g.MapGet("/", GetAll);
        g.MapGet("/upcoming", (int? days, ToirContext db) =>
            GetAll(DateOnly.FromDateTime(DateTime.Today), DateOnly.FromDateTime(DateTime.Today.AddDays(days ?? 7)), db));
        g.MapGet("/overdue", ( ToirContext db) =>
            GetAll(null, DateOnly.FromDateTime(DateTime.Today.AddDays(-1)), db, overdue: true));
        g.MapPost("/", Create);
        g.MapPost("/{id:int}/create-order", CreateOrderFromSchedule);

        return app;
    }
    public static async Task<IResult> GetAll(DateOnly? from, DateOnly? to, ToirContext db, bool overdue = false)
    {
        IQueryable<MaintenanceSchedule> q = db.MaintenanceSchedules.AsNoTracking().Include(x => x.EquipmentNavigation);

        if (from.HasValue)
            q = q.Where(s => s.PlannedDate >= from.Value);
        if (to.HasValue)
            q = q.Where(s => s.PlannedDate <= to.Value);
        if (overdue)
            q = q.Where(s => s.Status != "выполнено" && s.Status != "отменено");

        var list = await q.Select(s => new ScheduleResponse
        (s.Id, s.PlannedDate < DateOnly.FromDateTime(DateTime.Today) && s.Status != "выполнено" ? "просрочено" : s.Status!, 
        s.Equipment, s.EquipmentNavigation.Workshop, s.MaintenanceType, s.PlannedDate, s.Brigade)).ToListAsync();

        return Api.Ok(list);
    }
    private static async Task<IResult> Create(ScheduleRequest r, ToirContext db)
    {
        var s = new MaintenanceSchedule { Equipment = r.EquipmentId, MaintenanceType = r.TypeId, PlannedDate = r.PlannedDate, Status = "запланировано" };
        try
        {
            db.MaintenanceSchedules.Add(s);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Api.Bad("Не удалось создать");
        }

        return Api.Created(new { s.Id });
    }
    private static async Task<IResult> CreateOrderFromSchedule(int id, ToirContext db)
    {
        var r = await db.MaintenanceSchedules.Include(x => x.MaintenanceTypeNavigation)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (r is null) return Api.NotFound();
        if (r.WorkOrder.HasValue)
            return Api.Conflict("Заявка для этой записи графика уже создана");
        var order = new WorkOrderRequest(r.Equipment, r.MaintenanceTypeNavigation.Id, "плановая", $"Плановое ТО по графику: {r.MaintenanceTypeNavigation.Name}",
            "средний", "создана", null, r.PlannedDate, r.PlannedDate.AddDays(1));
        var createResult = await WorkOrders.Create(order, db);
        if (createResult is not Microsoft.AspNetCore.Http.HttpResults.Created<Api<CreatedResponse>> created)
            return createResult;

        r.WorkOrder = created.Value.Data.id;
        r.Status = "назначено";

        await db.SaveChangesAsync();

        return createResult;
    }
}
```