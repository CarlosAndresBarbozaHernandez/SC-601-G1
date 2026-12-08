namespace ProductDB.Business.BackgroundTasks
{
    /// <summary>
    /// Los ÚNICOS cuatro estados que maneja el módulo de Background Tasks.
    /// Se guardan tal cual en la columna dbo.Tasks.Status.
    /// </summary>
    public static class TaskStatuses
    {
        public const string New = "new";
        public const string InProgress = "in progress";
        public const string Completed = "completed";
        public const string Error = "error";
    }
}
