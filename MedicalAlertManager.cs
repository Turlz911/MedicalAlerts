using System;

public class MedicalAlertManager
{
    private int alertCount;
    private MedicalAlert[] activeAlerts;
    private ClinicalLogger clinicalLogger;

    public MedicalAlertManager(ClinicalLogger clinicalLogger)
    {
        this.clinicalLogger = clinicalLogger;
        alertCount = 0;
        activeAlerts = new MedicalAlert[100];
    }

    public MedicalAlert? EvaluateReading(int patientID,
                                        string sensorType,
                                        double value)
    {
        if (sensorType == "HeartRate")
        {
            if (value < 60 || value > 100)
            {
                return CreateAlert(patientID, "High");
            }
        }
        else if (sensorType == "Oxygen")
        {
            if (value < 95)
            {
                return CreateAlert(patientID, "High");
            }
        }
        else if (sensorType == "FallDetection")
        {
            if (value == 1)
            {
                return CreateAlert(patientID, "Critical");
            }
        }

        return null;
    }

    public MedicalAlert? CreateAlert(int patientID,
                                     string severity)
    {
        if (alertCount >= activeAlerts.Length)
        {
            Console.WriteLine("Alert storage is full.");
            return null;
        }

        MedicalAlert alert = new MedicalAlert(
            alertCount + 1, patientID, severity);

        activeAlerts[alertCount] = alert;
        alertCount++;

        // Log the medical alert
        ClinicalRecord record = new ClinicalRecord(
            patientID,
            "Medical Alert: " + severity,
            DateTime.Now);

        clinicalLogger.LogEvent(record);

        return alert;
    }

    public bool SendNotification(MedicalAlert alert)
    {
        if (alert == null)
        {
            return false;
        }

        int recipientID = 1;

        AlertNotification notification = new AlertNotification(
            alert.GetAlertID(),
            recipientID,
            alert.GetAlertDetails());

        return notification.SendNotification();
    }

    public bool ResolveAlert(int alertID)
    {
        for (int i = 0; i < alertCount; i++)
        {
            if (activeAlerts[i].GetAlertID() == alertID &&
                activeAlerts[i].GetStatus() == "Active")
            {
                activeAlerts[i].UpdateStatus("Resolved");

                Console.WriteLine("Alert successfully resolved.");

                return true;
            }
        }

        Console.WriteLine("Active alert not found.");

        return false;
    }
}