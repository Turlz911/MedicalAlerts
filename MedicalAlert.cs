using System;

public class MedicalAlert
{
    private int alertID;
    private int patientID;
    private string severity;
    private string status;

    public MedicalAlert(int alertID, int patientID, string severity)
    {
        this.alertID = alertID;
        this.patientID = patientID;
        this.severity = severity;
        this.status = "Active";
    }

    public string GetAlertDetails()
    {
        return "Alert ID: " + alertID +
               "\nPatient ID: " + patientID +
               "\nSeverity: " + severity +
               "\nStatus: " + status;
    }

    public void UpdateStatus(string status)
    {
        this.status = status;
    }

    public int GetAlertID()
    {
        return alertID;
    }

    public string GetStatus()
    {
        return status;
    }
}
