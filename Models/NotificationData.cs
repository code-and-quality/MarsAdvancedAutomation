

namespace MarsAdvancedAutomation.Models
{
    public class NotificationData
    {
        public CreateServiceRequest CreateRequest { get; set;}
        public NotificationHeader Notification { get; set;}
        public EmptyNotificationMessage emptyNotificationMessage { get; set; }


    }

    public class CreateServiceRequest
    {
        public string title { get; set;}
        public string message { get; set;}
    }

    public class NotificationHeader
    {
        public string NotificationHeading { get; set;}
    }

    public class EmptyNotificationMessage
    {
        public string EmptyNotificationMessageText { get; set; }
    }
}

