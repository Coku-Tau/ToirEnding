namespace Shared;

//оборудование
public record EquipmentQuery(int? WorkshopId, string? Status, string? Search, int PageSize = 3, int Page = 1);
public record EquipmentResponse(int Id, string InventoryNumber, string Status, int? TypeId, int WorkshopId, DateOnly ComDate, DateOnly? OpStart);
public record EquipmentDetailedResponse(EquipmentResponse Info, List<History> Histories, List<WorkOrderResponse> WorkOrders);
public record EquipmentRequest(string InventoryNumber, string Status, int WorkshopId, DateOnly ComDate, DateOnly? OpStart);

//заявки
public record WorkOrderQuery(int? WorkshopId, string? Status, string? Priority, DateOnly? StartDate, DateOnly? EndDate, int PageSize = 3, int Page = 1);
public record WorkOrderResponse(int Id, string Code, int EquipmentId, int? WorkshopId, string? Status, string? Type, string? Priority, DateOnly PlannedStart, DateOnly PlannedEnd);
public record WorkOrderDetailedResponse( WorkOrderResponse Info, List<History> Statuses, List<MaterialResponse> Materials);
public record WorkOrderRequest(int EquipmentId, int MaintenanceType, string Type, string Description, string Priority, string? Reason, DateOnly PlannedStart, DateOnly PlannedEnd);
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
public record MaterialResponse(int Id, string Name, string Location, decimal? Quantity);
public record MaterialRequest(int MaterialId, decimal Quantity);
public record History(DateTime? Date, string? Status);
public record CreatedResponse(int Id);

//s_2
public record BrigadeResponse(int Id, string Name, string Code, string Specialization, int? WorkshopId);
//авторизация 
public record LoginRequest(string Email, string Password);
public record LoginResponse(string Name, string Role, string? Workshop);

//аналитика