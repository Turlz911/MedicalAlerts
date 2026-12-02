using System;

public class AlertNotification
{
    private int alertID;
    private int recipientID;
    private string message;
    private DateTime sentTime;

    public AlertNotification(int alertID, int recipientID,
                             string message)
    {
        this.alertID = alertID;
        this.recipientID = recipientID;
        this.message = message;
    }

    public bool SendNotification()
    {
        if (recipientID <= 0 || string.IsNullOrEmpty(message))
        {
            return false;
        }

        sentTime = DateTime.Now;

        Console.WriteLine("Medical Alert Notification");
        Console.WriteLine("Alert ID: " + alertID);
        Console.WriteLine("Recipient ID: " + recipientID);
        Console.WriteLine("Message: " + message);
        Console.WriteLine("Sent Time: " + sentTime);

        return true;
    }
}