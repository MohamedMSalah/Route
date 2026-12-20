namespace Assignment09;

public abstract partial class Shipment
{
    private string trackingStatus = "Ready";

    public string GetTrackingStatus() => trackingStatus;

    private void InitializeTrackingStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
            throw new ArgumentException("Invalid tracking status", nameof(status));

        trackingStatus = status.Trim();
    }

    public void UpdateTrackingStatus(string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus))
            throw new ArgumentException("Invalid tracking status", nameof(newStatus));

        newStatus = newStatus.Trim();
        if (trackingStatus == newStatus)
            return;

        trackingStatus = newStatus;
        OnTrackingStatusChanged(newStatus);
    }

    partial void OnTrackingStatusChanged(string newStatus);
}
