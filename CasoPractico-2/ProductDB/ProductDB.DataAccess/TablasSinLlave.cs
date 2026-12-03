namespace ProductDB.DataAccess
{
    // UserRoles y UserActions NO tienen llave primaria en ProductDB.
    // El asistente del .edmx las excluye, así que se leen con SQL directo
    // (ver UserRoleRepository y UserActionRepository). Son solo de consulta.

    public class UserRole
    {
        public decimal? Id { get; set; }
        public decimal? RoldID { get; set; }
        public decimal? UserID { get; set; }
    }

    public class UserAction
    {
        public decimal? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
