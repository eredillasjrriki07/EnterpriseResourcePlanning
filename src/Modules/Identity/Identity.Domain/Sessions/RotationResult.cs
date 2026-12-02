namespace Identity.Domain.Sessions;

public enum RotationStatus { Rotated, Invalid, Expired, ReuseDetected }

// Expected outcomes are returned, not thrown. If reuse is detected, the session is revoked
// and that change must still be saved, which an exception would prevent.
public sealed record RotationResult(RotationStatus Status, RefreshToken? NewToken)
{
    public bool IsSuccess => Status == RotationStatus.Rotated;
}