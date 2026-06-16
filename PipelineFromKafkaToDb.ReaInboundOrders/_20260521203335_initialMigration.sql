/*
MigrationId:	20260521203335_initialMigration
ProductVersion:	8.0.14
*/

IF OBJECT_ID(N'fromKafka_ReaInboundOrder.[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE fromKafka_ReaInboundOrder.[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF SCHEMA_ID(N'fromKafka_ReaInboundOrder') IS NULL EXEC(N'CREATE SCHEMA [fromKafka_ReaInboundOrder];');
GO

CREATE TABLE [fromKafka_ReaInboundOrder].[InboundOrders] (
    [id] int NOT NULL IDENTITY,
    [inboundOrderEventType] varchar(50) NOT NULL,
    [longIdentifier] varchar(50) NULL,
    [inboundOrderNumber] varchar(50) NULL,
    [status] varchar(50) NOT NULL,
    [requestIdentifier] varchar(100) NULL,
    [replenishmentRequestIdentifier] varchar(100) NULL,
    [replenishmentRequestType] varchar(50) NULL,
    [containerNumber] varchar(50) NULL,
    [supplyChainCircuitType] varchar(50) NOT NULL,
    [linkedInboundOrderLongIdentifier] varchar(50) NULL,
    [linkedInboundOrderNumber] varchar(50) NULL,
    [comment] varchar(500) NULL,
    [closureDate] datetime2 NULL,
    [cancellationDate] datetime2 NULL,
    [cancellationReasonCode] varchar(50) NULL,
    [cancellationReasonDesignation] varchar(255) NULL,
    [userIdentifier] varchar(100) NULL,
    [incotermCode] varchar(5) NULL,
    [incotermLocation] varchar(10) NULL,
    [initialDeliveryDateAtIncotermLocation] datetime2 NULL,
    [deliveryDateAtIncotermLocation] datetime2 NULL,
    [replenishmentCircuitType] varchar(50) NOT NULL,
    [source] varchar(50) NULL,
    [inboundOrderOrderingCompanyIdentifier] varchar(50) NULL,
    [receivedDate] datetime2 NULL,
    [approvalDate] datetime2 NULL,
    [preparationStartDate] datetime2 NULL,
    [shippingLocationBusinessUnitIdentifier] varchar(20) NULL,
    [shippingLocationIdentifier] varchar(50) NULL,
    [shippingLocationGLN] varchar(20) NULL,
    [shippingLocationType] varchar(50) NOT NULL,
    [transitLocationBusinessUnitIdentifier] varchar(20) NULL,
    [transitLocationIdentifier] varchar(50) NULL,
    [transitLocationGLN] varchar(20) NULL,
    [transitLocationType] varchar(50) NOT NULL,
    [deliveryLocationBusinessUnitIdentifier] varchar(20) NULL,
    [deliveryLocationIdentifier] varchar(50) NULL,
    [deliveryLocationGLN] varchar(20) NULL,
    [deliveryLocationType] varchar(50) NOT NULL,
    [invoicingLocationBusinessUnitIdentifier] varchar(20) NULL,
    [invoicingLocationIdentifier] varchar(50) NULL,
    [invoicingLocationGLN] varchar(20) NULL,
    [invoicingLocationType] varchar(50) NOT NULL,
    [initialShippingDateAtShippingLocation] datetime2 NULL,
    [shippingDateAtShippingLocation] datetime2 NULL,
    [initialDeliveryDateAtTransitLocation] datetime2 NULL,
    [deliveryDateAtTransitLocation] datetime2 NULL,
    [initialShippingDateAtTransitLocation] datetime2 NULL,
    [shippingDateAtTransitLocation] datetime2 NULL,
    [initialDeliveryDateAtDeliveryLocation] datetime2 NULL,
    [deliveryDateAtDeliveryLocation] datetime2 NULL,
    [inboundOrderPartialDeliveryAllowed] bit NULL,
    [updateDate] datetime2 NULL,
    [sendlessType] bit NULL,
    [KM_Key] varchar(50) NULL,
    [KM_Partition] int NOT NULL,
    [KM_Offset] bigint NOT NULL,
    [KM_Timestamp] datetime2 NOT NULL,
    [rowInsertDatetime] datetime NOT NULL DEFAULT (GETUTCDATE()),
    CONSTRAINT [PK_InboundOrders] PRIMARY KEY ([id])
);
GO

CREATE TABLE [fromKafka_ReaInboundOrder].[InboundOrderLines] (
    [id] int NOT NULL IDENTITY,
    [inboundOrderId] int NOT NULL,
    [inboundOrderLineIdentifier] varchar(50) NULL,
    [productReferenceBU] varchar(50) NULL,
    [productReferenceADEO] varchar(50) NULL,
    [productGTIN] varchar(20) NULL,
    [inboundOrderLineProductConsumerUnit] varchar(50) NULL,
    [initialGrossProductQuantity] float NULL,
    [initialProductQuantity] float NOT NULL,
    [productQuantity] float NULL,
    [productQuantityAssignedOnShipmentLoading] float NULL,
    [productQuantityAlreadyShipped] float NULL,
    [remainingProductQuantityToShip] float NULL,
    [productQuantityAlreadyReceived] float NULL,
    [remainingProductQuantityToReceive] float NULL,
    [initialInboundOrderLineShippingDateAtShippingLocation] datetime2 NOT NULL,
    [inboundOrderLineShippingDateAtShippingLocation] datetime2 NULL,
    [initialInboundOrderLineDeliveryDateAtIncotermLocation] datetime2 NOT NULL,
    [inboundOrderLineDeliveryDateAtIncotermLocation] datetime2 NULL,
    [initialInboundOrderLineDeliveryDateAtTransitLocation] datetime2 NOT NULL,
    [inboundOrderLineDeliveryDateAtTransitLocation] datetime2 NULL,
    [initialInboundOrderLineShippingDateAtTransitLocation] datetime2 NOT NULL,
    [inboundOrderLineShippingDateAtTransitLocation] datetime2 NULL,
    [initialInboundOrderLineDeliveryDateAtDeliveryLocation] datetime2 NOT NULL,
    [inboundOrderLineDeliveryDateAtDeliveryLocation] datetime2 NULL,
    [replenishmentRequestIdentifier] varchar(100) NULL,
    [updateDate] datetime2 NULL,
    [userIdentifier] varchar(100) NULL,
    [initialProductOuter] float NULL,
    [initialProductPackaging] varchar(50) NULL,
    [initialProductPackagingQuantity] int NULL,
    [productOuter] float NULL,
    [productPackaging] varchar(50) NULL,
    [productPackagingQuantity] int NULL,
    [stockReservationIdentifiers] nvarchar(max) NULL,
    [inboundOrderLineOwnerType] varchar(50) NULL,
    [inboundOrderLineOwnerIdentifier] varchar(100) NULL,
    [rowInsertDatetime] datetime NOT NULL DEFAULT (GETUTCDATE()),
    CONSTRAINT [PK_InboundOrderLines] PRIMARY KEY ([id]),
    CONSTRAINT [FK_InboundOrderLines_InboundOrders_inboundOrderId] FOREIGN KEY ([inboundOrderId]) REFERENCES [fromKafka_ReaInboundOrder].[InboundOrders] ([id]) ON DELETE CASCADE
);
GO

CREATE TABLE [fromKafka_ReaInboundOrder].[AdditionalDescriptions] (
    [id] int NOT NULL IDENTITY,
    [inboundOrderLineId] int NOT NULL,
    [additionalDescription] varchar(1000) NULL,
    [rowInsertDatetime] datetime NOT NULL DEFAULT (GETUTCDATE()),
    CONSTRAINT [PK_AdditionalDescriptions] PRIMARY KEY ([id]),
    CONSTRAINT [FK_AdditionalDescriptions_InboundOrderLines_inboundOrderLineId] FOREIGN KEY ([inboundOrderLineId]) REFERENCES [fromKafka_ReaInboundOrder].[InboundOrderLines] ([id]) ON DELETE CASCADE
);
GO

CREATE TABLE [fromKafka_ReaInboundOrder].[InboundOrderLineGoodsReceivings] (
    [id] int NOT NULL IDENTITY,
    [inboundOrderLineId] int NOT NULL,
    [goodsReceivingIdentifier] varchar(50) NULL,
    [goodsReceivingLineIdentifier] varchar(50) NULL,
    [shippingLocationBusinessUnitIdentifier] varchar(20) NULL,
    [shippingLocationIdentifier] varchar(50) NULL,
    [shippingLocationGLN] varchar(20) NULL,
    [shippingLocationType] varchar(50) NOT NULL,
    [deliveryLocationBusinessUnitIdentifier] varchar(20) NULL,
    [deliveryLocationIdentifier] varchar(50) NULL,
    [deliveryLocationGLN] varchar(20) NULL,
    [deliveryLocationType] varchar(50) NOT NULL,
    [inboundOrderLineGoodsReceivingStartDate] datetime2 NULL,
    [inboundOrderLineGoodsReceivingClosedDate] datetime2 NULL,
    [shipmentLoadingIdentifier] varchar(50) NULL,
    [deliveryNoteNumber] varchar(100) NULL,
    [deliveryNoteQuantity] float NULL,
    [rowInsertDatetime] datetime NOT NULL DEFAULT (GETUTCDATE()),
    CONSTRAINT [PK_InboundOrderLineGoodsReceivings] PRIMARY KEY ([id]),
    CONSTRAINT [FK_InboundOrderLineGoodsReceivings_InboundOrderLines_inboundOrderLineId] FOREIGN KEY ([inboundOrderLineId]) REFERENCES [fromKafka_ReaInboundOrder].[InboundOrderLines] ([id]) ON DELETE CASCADE
);
GO

CREATE TABLE [fromKafka_ReaInboundOrder].[InboundOrderLineShipmentLoadings] (
    [id] int NOT NULL IDENTITY,
    [inboundOrderLineId] int NOT NULL,
    [shipmentLoadingIdentifier] varchar(50) NULL,
    [shipmentLoadingShipUnitIdentifier] varchar(100) NULL,
    [shipmentLoadingShipUnitLineIdentifier] varchar(50) NULL,
    [shippingLocationBusinessUnitIdentifier] varchar(20) NULL,
    [shippingLocationIdentifier] varchar(50) NULL,
    [shippingLocationGLN] varchar(20) NULL,
    [shippingLocationType] varchar(50) NOT NULL,
    [deliveryLocationBusinessUnitIdentifier] varchar(20) NULL,
    [deliveryLocationIdentifier] varchar(50) NULL,
    [deliveryLocationGLN] varchar(20) NULL,
    [deliveryLocationType] varchar(50) NOT NULL,
    [inboundOrderLineShipmentLoadingDate] datetime2 NULL,
    [inboundOrderLineProductQuantityAssignedOnShipmentLoading] float NULL,
    [inboundOrderLineShippedQuantity] float NULL,
    [inboundOrderLineShipmentLoadingStatus] varchar(50) NULL,
    [inboundOrderLineGoodsReceivingStartDate] datetime2 NULL,
    [goodsReceivingIdentifier] varchar(50) NULL,
    [rowInsertDatetime] datetime NOT NULL DEFAULT (GETUTCDATE()),
    CONSTRAINT [PK_InboundOrderLineShipmentLoadings] PRIMARY KEY ([id]),
    CONSTRAINT [FK_InboundOrderLineShipmentLoadings_InboundOrderLines_inboundOrderLineId] FOREIGN KEY ([inboundOrderLineId]) REFERENCES [fromKafka_ReaInboundOrder].[InboundOrderLines] ([id]) ON DELETE CASCADE
);
GO

CREATE TABLE [fromKafka_ReaInboundOrder].[ReceivedQuantities] (
    [id] int NOT NULL IDENTITY,
    [inboundOrderLineGoodsReceivingId] int NOT NULL,
    [inboundOrderLineGoodsReceivingEventIdentifier] varchar(100) NULL,
    [receivedQuantity] float NOT NULL,
    [receivedProductQualification] varchar(50) NOT NULL,
    [inboundOrderLineGoodsReceivingCompletionDate] datetime2 NULL,
    [logisticZoneIdentifier] varchar(50) NULL,
    [buildingIdentifier] varchar(50) NULL,
    [rowInsertDatetime] datetime NOT NULL DEFAULT (GETUTCDATE()),
    CONSTRAINT [PK_ReceivedQuantitys] PRIMARY KEY ([id]),
    CONSTRAINT [FK_ReceivedQuantitys_InboundOrderLineGoodsReceivings_inboundOrderLineGoodsReceivingId] FOREIGN KEY ([inboundOrderLineGoodsReceivingId]) REFERENCES [fromKafka_ReaInboundOrder].[InboundOrderLineGoodsReceivings] ([id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_AdditionalDescriptions_inboundOrderLineId] ON [fromKafka_ReaInboundOrder].[AdditionalDescriptions] ([inboundOrderLineId]);
GO

CREATE INDEX [IX_InboundOrderLineGoodsReceivings_inboundOrderLineId] ON [fromKafka_ReaInboundOrder].[InboundOrderLineGoodsReceivings] ([inboundOrderLineId]);
GO

CREATE INDEX [IX_InboundOrderLines_inboundOrderId] ON [fromKafka_ReaInboundOrder].[InboundOrderLines] ([inboundOrderId]);
GO

CREATE INDEX [IX_InboundOrderLineShipmentLoadings_inboundOrderLineId] ON [fromKafka_ReaInboundOrder].[InboundOrderLineShipmentLoadings] ([inboundOrderLineId]);
GO

CREATE INDEX [IX_ReceivedQuantitys_inboundOrderLineGoodsReceivingId] ON [fromKafka_ReaInboundOrder].[ReceivedQuantitys] ([inboundOrderLineGoodsReceivingId]);
GO

INSERT INTO fromKafka_ReaInboundOrder.[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260521203335_initialMigration', N'8.0.14');
GO

COMMIT;
GO

