using System.Runtime.Serialization;

namespace QuickBooksSharp
{
    /// <summary>
    /// Operation that produced a CloudEvents webhook notification.
    /// Parsed from the <c>type</c> field (e.g. <c>qbo.invoice.updated.v1</c>).
    /// </summary>
    public enum CloudEventOperation
    {
        Unspecified = 0,
        [EnumMember(Value = "created")]
        Created,
        [EnumMember(Value = "updated")]
        Updated,
        [EnumMember(Value = "deleted")]
        Deleted,
        [EnumMember(Value = "merged")]
        Merged,
        [EnumMember(Value = "voided")]
        Voided,
    }
}
