DECLARE @ProcessingDate DATETIME = GETDATE();

BEGIN TRANSACTION;
BEGIN TRY

    UPDATE target
    SET
        target.PurchaseStatus = source.PurchaseStatus,
        target.ProcessingDate = @ProcessingDate
    FROM dbo.PurchasesSnapshot AS target
    INNER JOIN dbo.Purchases AS source
        ON  target.WebsiteId       = source.WebsiteId
        AND target.ProductId        = source.ProductId
        AND target.UnitOfMeasureId  = source.UnitOfMeasureId;

    INSERT INTO dbo.PurchasesSnapshot
    (
        WebsiteId,
        ProductId,
        UnitOfMeasureId,
        PurchaseStatus,
        ProcessingDate
    )
    SELECT
        source.WebsiteId,
        source.ProductId,
        source.UnitOfMeasureId,
        source.PurchaseStatus,
        @ProcessingDate
    FROM dbo.Purchases AS source
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.PurchasesSnapshot AS snap WITH (UPDLOCK, HOLDLOCK)
        WHERE snap.WebsiteId       = source.WebsiteId
          AND snap.ProductId        = source.ProductId
          AND snap.UnitOfMeasureId  = source.UnitOfMeasureId
    );

    COMMIT TRANSACTION;

END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
