using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace QuickBooksSharp
{
    /// <summary>
    /// A QuickBooks webhook notification in the CloudEvents v1.0 format.
    /// The HTTP request body is a JSON array of these objects.
    ///
    /// <para>Documentation: https://developer.intuit.com/app/developer/qbo/docs/develop/webhooks </para>
    /// <para>Migration notice: https://medium.com/intuitdev/upcoming-change-to-webhooks-payload-structure-2a87dab642d0 </para>
    /// </summary>
    /// <remarks>
    /// Unlike the legacy <see cref="WebhookEvent"/> format, each notification in the array
    /// represents a single entity change, and a single HTTP request may contain events
    /// for multiple QuickBooks companies (distinguished by <see cref="IntuitAccountId"/>).
    /// </remarks>
    public class CloudEventNotification
    {
        /// <summary>CloudEvents spec version (e.g. <c>"1.0"</c>).</summary>
        [JsonPropertyName("specversion")]
        public string SpecVersion { get; set; } = default!;

        /// <summary>Unique identifier of the event.</summary>
        [JsonPropertyName("id")]
        public string Id { get; set; } = default!;

        /// <summary>
        /// Opaque source identifier for the event (e.g. <c>"intuit.dsnBgbse...="</c>).
        /// </summary>
        [JsonPropertyName("source")]
        public string Source { get; set; } = default!;

        /// <summary>
        /// Event type in the form <c>qbo.{entity}.{operation}.v1</c>, e.g. <c>qbo.invoice.updated.v1</c>.
        /// Use <see cref="Entity"/> and <see cref="Operation"/> to access the parsed values.
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = default!;

        /// <summary>Content type of the <see cref="Data"/> payload (e.g. <c>"application/json"</c>).</summary>
        [JsonPropertyName("datacontenttype")]
        public string? DataContentType { get; set; }

        /// <summary>Timestamp of the event in UTC.</summary>
        [JsonPropertyName("time")]
        public DateTime Time { get; set; }

        /// <summary>The ID of the changed entity.</summary>
        [JsonPropertyName("intuitentityid")]
        public string IntuitEntityId { get; set; } = default!;

        /// <summary>The QuickBooks company realm ID that the event belongs to.</summary>
        [JsonPropertyName("intuitaccountid")]
        public string IntuitAccountId { get; set; } = default!;

        /// <summary>
        /// Event-specific payload. Currently sent as an empty object by Intuit; retained for forward compatibility.
        /// </summary>
        [JsonPropertyName("data")]
        public JsonElement? Data { get; set; }

        /// <summary>
        /// Entity that changed, parsed from <see cref="Type"/>. Returns <c>null</c> if the entity
        /// segment is missing or not a known <see cref="EntityChangedName"/>.
        /// </summary>
        [JsonIgnore]
        public EntityChangedName? Entity
        {
            get
            {
                var segment = GetTypeSegment(1);
                if (segment == null)
                    return null;
                return Enum.TryParse<EntityChangedName>(segment, ignoreCase: true, out var entity) ? entity : null;
            }
        }

        /// <summary>
        /// Operation that produced the event, parsed from <see cref="Type"/>. Returns <c>null</c>
        /// if the operation segment is missing or not a known <see cref="CloudEventOperation"/>.
        /// </summary>
        [JsonIgnore]
        public CloudEventOperation? Operation
        {
            get
            {
                var segment = GetTypeSegment(2);
                if (segment == null)
                    return null;
                return Enum.TryParse<CloudEventOperation>(segment, ignoreCase: true, out var op) ? op : null;
            }
        }

        private string? GetTypeSegment(int index)
        {
            if (string.IsNullOrEmpty(Type))
                return null;
            var parts = Type.Split('.');
            return index < parts.Length ? parts[index] : null;
        }
    }
}
