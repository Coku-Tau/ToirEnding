namespace shared;
//авторизация
public record LoginRequest(string Email, string Password);
public record LoginResponse(string Name, string Role, int? Workshop);

//оборудование
public record EquipmentQuery(int? WorkshopId, string? Status, string? Search, int PageSize = 3, int Page = 1);
public record EquipmentResponse(int Id, string InventoryNumber, string Status, int? TypeId, int WorkshopId, DateOnly ComDate, DateOnly? OpStart);
public record EquipmentDetailedResponse(EquipmentResponse Info, List<History> Histories, List<WorkOrderResponse> WorkOrders);
public record EquipmentRequest(string InventoryNumber, string Status, int WorkshopId, DateOnly ComDate, DateOnly? OpStart);


//заявки
public record WorkOrderQuery(int? WorkshopId, string? Status, string? Priority, DateOnly? StartDate, DateOnly? EndDate, int PageSize = 3, int Page = 1);
public record WorkOrderResponse(int Id, int EquipmentId, int? WorkshopId, string? Status, string? Type, string? Priority, DateOnly PlannedStart, DateOnly PlannedEnd);
public record WorkOrderDetailedResponse( WorkOrderResponse Info, List<History> Statuses, List<Writeoffs> Materials);
public record Writeoffs(int Id, string Material, string Quantity);
public record WorkOrderRequest(int EquipmentId, string Type, string Description, string Priority, string? Reason, DateOnly PlannedStart, DateOnly PlannedEnd);
//виды ТО
//график ТО
//вспомогательные
public record History(DateTime? Date, string? Status);
//аналитика