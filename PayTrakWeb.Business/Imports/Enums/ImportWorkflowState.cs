namespace PayTrakWeb.Business.Imports.Enums;

public enum ImportWorkflowState
{
    Draft = 0,
    Uploaded = 1,
    SchemaValidated = 2,
    HeaderMapped = 3,
    DataValidated = 4,
    DuplicateReviewRequired = 5,
    Staged = 6,
    ReadyForCommit = 7,
    Committed = 8,
    Failed = 9,
    Archived = 10,
    Paused = 11,
    AwaitingReview = 12,
    RecoverableFailure = 13
}
