namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>
    /// What a borrower picked under Equipment. It is only used to make a subject
    /// when the borrower did not type one, so it is not stored in the database.
    /// </summary>
    public enum RequestType
    {
        /// <summary>Nothing was picked.</summary>
        General,

        /// <summary>"Asking about an equipment".</summary>
        Question,

        /// <summary>An item from the catalog, or something that is not in the list.</summary>
        Equipment
    }
}
