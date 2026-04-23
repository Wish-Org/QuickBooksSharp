using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Text.Json;

namespace QuickBooksSharp.Tests
{
    [TestClass]
    public class WebhookEventTests
    {
        private readonly string _validNotification =
@"{
    ""eventNotifications"":[
        { 
            ""realmId"":""4620816365179422850"",
            ""dataChangeEvent"": {
                ""entities"": [
                    {
                        ""name"":""Customer"",
                        ""id"":""2"",
                        ""operation"":""Update"",
                        ""lastUpdated"":""2021-09-28T15:27:59.000Z""
                    },
                    {
                        ""name"":""Invoice"",
                        ""id"":""3"",
                        ""operation"":""Void"",
                        ""lastUpdated"":""2021-10-28T15:27:59.000Z""
                    },
                    {
                        ""name"":""CreditMemo"",
                        ""id"":""4"",
                        ""operation"":""merge"",
                        ""lastUpdated"":""2021-11-28T15:27:59.000Z"",
                        ""deletedId"":""5""
                    }
                ]
            }
        }
    ]
}";

        [TestMethod]
        public void ShouldDeserializeValidJson()
        {
            WebhookEvent notification = JsonSerializer.Deserialize<WebhookEvent>(_validNotification, QuickBooksHttpClient.JsonSerializerOptions);

            Assert.IsNotNull(notification);
            Assert.IsNotNull(notification.EventNotifications);
            Assert.IsTrue(notification.EventNotifications.Length > 0);
            Assert.IsNotNull(notification.EventNotifications[0]);
            Assert.IsNotNull(notification.EventNotifications[0].DataChangeEvent);
            Assert.IsNotNull(notification.EventNotifications[0].DataChangeEvent.Entities);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities.Length > 0);
            // Customer
            Assert.IsNotNull(notification.EventNotifications[0].DataChangeEvent.Entities[0]);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[0].Id == "2");
            Assert.IsNull(notification.EventNotifications[0].DataChangeEvent.Entities[0].DeletedId);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[0].Name == EntityChangedName.Customer);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[0].Operation == Entities.OperationEnum.update);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[0].LastUpdated == new DateTime(2021, 9, 28, 15, 27, 59, DateTimeKind.Utc));
            // Invoice
            Assert.IsNotNull(notification.EventNotifications[0].DataChangeEvent.Entities[1]);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[1].Id == "3");
            Assert.IsNull(notification.EventNotifications[0].DataChangeEvent.Entities[1].DeletedId);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[1].Name == EntityChangedName.Invoice);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[1].Operation == Entities.OperationEnum.@void);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[1].LastUpdated == new DateTime(2021, 10, 28, 15, 27, 59, DateTimeKind.Utc));
            // CreditMemo
            Assert.IsNotNull(notification.EventNotifications[0].DataChangeEvent.Entities[2]);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[2].Id == "4");
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[2].DeletedId == "5");
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[2].Name == EntityChangedName.CreditMemo);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[2].Operation == Entities.OperationEnum.merge);
            Assert.IsTrue(notification.EventNotifications[0].DataChangeEvent.Entities[2].LastUpdated == new DateTime(2021, 11, 28, 15, 27, 59, DateTimeKind.Utc));
        }

        private readonly string _validCloudEventsNotification =
@"[
    {
        ""specversion"": ""1.0"",
        ""id"": ""88cd52aa-33b6-4351-9aa4-47572edbd068"",
        ""source"": ""intuit.dsnBgbseACLLRZNxo2dfc4evmEJdxde58xeeYcZliOU="",
        ""type"": ""qbo.customer.created.v1"",
        ""datacontenttype"": ""application/json"",
        ""time"": ""2025-09-10T21:31:25.179Z"",
        ""intuitentityid"": ""1234"",
        ""intuitaccountid"": ""310687"",
        ""data"": {}
    },
    {
        ""specversion"": ""1.0"",
        ""id"": ""a1b2c3d4-0000-1111-2222-333344445555"",
        ""source"": ""intuit.dsnBgbseACLLRZNxo2dfc4evmEJdxde58xeeYcZliOU="",
        ""type"": ""qbo.invoice.voided.v1"",
        ""datacontenttype"": ""application/json"",
        ""time"": ""2025-09-10T21:32:00.000Z"",
        ""intuitentityid"": ""99"",
        ""intuitaccountid"": ""4620816365179422850"",
        ""data"": {}
    },
    {
        ""specversion"": ""1.0"",
        ""id"": ""c0ffee00-dead-beef-cafe-000000000001"",
        ""source"": ""intuit.dsnBgbseACLLRZNxo2dfc4evmEJdxde58xeeYcZliOU="",
        ""type"": ""qbo.creditmemo.merged.v1"",
        ""datacontenttype"": ""application/json"",
        ""time"": ""2025-09-10T21:33:00.000Z"",
        ""intuitentityid"": ""4"",
        ""intuitaccountid"": ""4620816365179422850"",
        ""data"": {}
    }
]";

        [TestMethod]
        public void ShouldDeserializeCloudEventsJson()
        {
            CloudEventNotification[] notifications = JsonSerializer.Deserialize<CloudEventNotification[]>(_validCloudEventsNotification, QuickBooksHttpClient.JsonSerializerOptions)!;

            Assert.IsNotNull(notifications);
            Assert.AreEqual(3, notifications.Length);

            // Customer created
            var customerEvent = notifications[0];
            Assert.AreEqual("1.0", customerEvent.SpecVersion);
            Assert.AreEqual("88cd52aa-33b6-4351-9aa4-47572edbd068", customerEvent.Id);
            Assert.AreEqual("qbo.customer.created.v1", customerEvent.Type);
            Assert.AreEqual("application/json", customerEvent.DataContentType);
            Assert.AreEqual("1234", customerEvent.IntuitEntityId);
            Assert.AreEqual("310687", customerEvent.IntuitAccountId);
            Assert.AreEqual(new DateTime(2025, 9, 10, 21, 31, 25, 179, DateTimeKind.Utc), customerEvent.Time);
            Assert.AreEqual(EntityChangedName.Customer, customerEvent.Entity);
            Assert.AreEqual(CloudEventOperation.Created, customerEvent.Operation);

            // Invoice voided
            var invoiceEvent = notifications[1];
            Assert.AreEqual("qbo.invoice.voided.v1", invoiceEvent.Type);
            Assert.AreEqual(EntityChangedName.Invoice, invoiceEvent.Entity);
            Assert.AreEqual(CloudEventOperation.Voided, invoiceEvent.Operation);
            Assert.AreEqual("99", invoiceEvent.IntuitEntityId);

            // CreditMemo merged (case-insensitive entity match)
            var creditMemoEvent = notifications[2];
            Assert.AreEqual("qbo.creditmemo.merged.v1", creditMemoEvent.Type);
            Assert.AreEqual(EntityChangedName.CreditMemo, creditMemoEvent.Entity);
            Assert.AreEqual(CloudEventOperation.Merged, creditMemoEvent.Operation);
        }

        [TestMethod]
        public void CloudEventWithUnknownEntityReturnsNullEntity()
        {
            var json = @"[{
                ""specversion"":""1.0"",
                ""id"":""x"",
                ""source"":""intuit.abc"",
                ""type"":""qbo.somethingnew.created.v1"",
                ""time"":""2025-09-10T21:31:25.179Z"",
                ""intuitentityid"":""1"",
                ""intuitaccountid"":""2"",
                ""data"":{}
            }]";
            var events = JsonSerializer.Deserialize<CloudEventNotification[]>(json, QuickBooksHttpClient.JsonSerializerOptions)!;

            Assert.IsNull(events[0].Entity);
            Assert.AreEqual(CloudEventOperation.Created, events[0].Operation);
        }
    }
}
