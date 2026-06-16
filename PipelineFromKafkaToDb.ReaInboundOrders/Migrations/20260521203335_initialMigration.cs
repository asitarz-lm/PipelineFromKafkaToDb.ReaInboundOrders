using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PipelineFromKafkaToDb.ReaInboundOrders.Migrations
{
    /// <inheritdoc />
    public partial class initialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "fromKafka_ReaInboundOrder");

            migrationBuilder.CreateTable(
                name: "InboundOrders",
                schema: "fromKafka_ReaInboundOrder",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    inboundOrderEventType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    longIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    inboundOrderNumber = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    status = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    requestIdentifier = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    replenishmentRequestIdentifier = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    replenishmentRequestType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    containerNumber = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    supplyChainCircuitType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    linkedInboundOrderLongIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    linkedInboundOrderNumber = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    comment = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: true),
                    closureDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cancellationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cancellationReasonCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    cancellationReasonDesignation = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    userIdentifier = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    incotermCode = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true),
                    incotermLocation = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    initialDeliveryDateAtIncotermLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deliveryDateAtIncotermLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    replenishmentCircuitType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    source = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    inboundOrderOrderingCompanyIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    receivedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    approvalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    preparationStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    shippingLocationBusinessUnitIdentifier = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    shippingLocationIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    shippingLocationGLN = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    shippingLocationType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    transitLocationBusinessUnitIdentifier = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    transitLocationIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    transitLocationGLN = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    transitLocationType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    deliveryLocationBusinessUnitIdentifier = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    deliveryLocationIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    deliveryLocationGLN = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    deliveryLocationType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    invoicingLocationBusinessUnitIdentifier = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    invoicingLocationIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    invoicingLocationGLN = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    invoicingLocationType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    initialShippingDateAtShippingLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    shippingDateAtShippingLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    initialDeliveryDateAtTransitLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deliveryDateAtTransitLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    initialShippingDateAtTransitLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    shippingDateAtTransitLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    initialDeliveryDateAtDeliveryLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deliveryDateAtDeliveryLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    inboundOrderPartialDeliveryAllowed = table.Column<bool>(type: "bit", nullable: true),
                    updateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    sendlessType = table.Column<bool>(type: "bit", nullable: true),
                    KM_Key = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    KM_Partition = table.Column<int>(type: "int", nullable: false),
                    KM_Offset = table.Column<long>(type: "bigint", nullable: false),
                    KM_Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    rowInsertDatetime = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InboundOrders", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "InboundOrderLines",
                schema: "fromKafka_ReaInboundOrder",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    inboundOrderId = table.Column<int>(type: "int", nullable: false),
                    inboundOrderLineIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    productReferenceBU = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    productReferenceADEO = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    productGTIN = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    inboundOrderLineProductConsumerUnit = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    initialGrossProductQuantity = table.Column<double>(type: "float", nullable: true),
                    initialProductQuantity = table.Column<double>(type: "float", nullable: false),
                    productQuantity = table.Column<double>(type: "float", nullable: true),
                    productQuantityAssignedOnShipmentLoading = table.Column<double>(type: "float", nullable: true),
                    productQuantityAlreadyShipped = table.Column<double>(type: "float", nullable: true),
                    remainingProductQuantityToShip = table.Column<double>(type: "float", nullable: true),
                    productQuantityAlreadyReceived = table.Column<double>(type: "float", nullable: true),
                    remainingProductQuantityToReceive = table.Column<double>(type: "float", nullable: true),
                    initialInboundOrderLineShippingDateAtShippingLocation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    inboundOrderLineShippingDateAtShippingLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    initialInboundOrderLineDeliveryDateAtIncotermLocation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    inboundOrderLineDeliveryDateAtIncotermLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    initialInboundOrderLineDeliveryDateAtTransitLocation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    inboundOrderLineDeliveryDateAtTransitLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    initialInboundOrderLineShippingDateAtTransitLocation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    inboundOrderLineShippingDateAtTransitLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    initialInboundOrderLineDeliveryDateAtDeliveryLocation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    inboundOrderLineDeliveryDateAtDeliveryLocation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    replenishmentRequestIdentifier = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    updateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    userIdentifier = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    initialProductOuter = table.Column<double>(type: "float", nullable: true),
                    initialProductPackaging = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    initialProductPackagingQuantity = table.Column<int>(type: "int", nullable: true),
                    productOuter = table.Column<double>(type: "float", nullable: true),
                    productPackaging = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    productPackagingQuantity = table.Column<int>(type: "int", nullable: true),
                    stockReservationIdentifiers = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    inboundOrderLineOwnerType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    inboundOrderLineOwnerIdentifier = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    rowInsertDatetime = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InboundOrderLines", x => x.id);
                    table.ForeignKey(
                        name: "FK_InboundOrderLines_InboundOrders_inboundOrderId",
                        column: x => x.inboundOrderId,
                        principalSchema: "fromKafka_ReaInboundOrder",
                        principalTable: "InboundOrders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdditionalDescriptions",
                schema: "fromKafka_ReaInboundOrder",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    inboundOrderLineId = table.Column<int>(type: "int", nullable: false),
                    additionalDescription = table.Column<string>(type: "varchar(1000)", unicode: false, maxLength: 1000, nullable: true),
                    rowInsertDatetime = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdditionalDescriptions", x => x.id);
                    table.ForeignKey(
                        name: "FK_AdditionalDescriptions_InboundOrderLines_inboundOrderLineId",
                        column: x => x.inboundOrderLineId,
                        principalSchema: "fromKafka_ReaInboundOrder",
                        principalTable: "InboundOrderLines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InboundOrderLineGoodsReceivings",
                schema: "fromKafka_ReaInboundOrder",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    inboundOrderLineId = table.Column<int>(type: "int", nullable: false),
                    goodsReceivingIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    goodsReceivingLineIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    shippingLocationBusinessUnitIdentifier = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    shippingLocationIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    shippingLocationGLN = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    shippingLocationType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    deliveryLocationBusinessUnitIdentifier = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    deliveryLocationIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    deliveryLocationGLN = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    deliveryLocationType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    inboundOrderLineGoodsReceivingStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    inboundOrderLineGoodsReceivingClosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    shipmentLoadingIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    deliveryNoteNumber = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    deliveryNoteQuantity = table.Column<double>(type: "float", nullable: true),
                    rowInsertDatetime = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InboundOrderLineGoodsReceivings", x => x.id);
                    table.ForeignKey(
                        name: "FK_InboundOrderLineGoodsReceivings_InboundOrderLines_inboundOrderLineId",
                        column: x => x.inboundOrderLineId,
                        principalSchema: "fromKafka_ReaInboundOrder",
                        principalTable: "InboundOrderLines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InboundOrderLineShipmentLoadings",
                schema: "fromKafka_ReaInboundOrder",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    inboundOrderLineId = table.Column<int>(type: "int", nullable: false),
                    shipmentLoadingIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    shipmentLoadingShipUnitIdentifier = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    shipmentLoadingShipUnitLineIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    shippingLocationBusinessUnitIdentifier = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    shippingLocationIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    shippingLocationGLN = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    shippingLocationType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    deliveryLocationBusinessUnitIdentifier = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    deliveryLocationIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    deliveryLocationGLN = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    deliveryLocationType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    inboundOrderLineShipmentLoadingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    inboundOrderLineProductQuantityAssignedOnShipmentLoading = table.Column<double>(type: "float", nullable: true),
                    inboundOrderLineShippedQuantity = table.Column<double>(type: "float", nullable: true),
                    inboundOrderLineShipmentLoadingStatus = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    inboundOrderLineGoodsReceivingStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    goodsReceivingIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    rowInsertDatetime = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InboundOrderLineShipmentLoadings", x => x.id);
                    table.ForeignKey(
                        name: "FK_InboundOrderLineShipmentLoadings_InboundOrderLines_inboundOrderLineId",
                        column: x => x.inboundOrderLineId,
                        principalSchema: "fromKafka_ReaInboundOrder",
                        principalTable: "InboundOrderLines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReceivedQuantitys",
                schema: "fromKafka_ReaInboundOrder",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    inboundOrderLineGoodsReceivingId = table.Column<int>(type: "int", nullable: false),
                    inboundOrderLineGoodsReceivingEventIdentifier = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    receivedQuantity = table.Column<double>(type: "float", nullable: false),
                    receivedProductQualification = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    inboundOrderLineGoodsReceivingCompletionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    logisticZoneIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    buildingIdentifier = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    rowInsertDatetime = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceivedQuantitys", x => x.id);
                    table.ForeignKey(
                        name: "FK_ReceivedQuantitys_InboundOrderLineGoodsReceivings_inboundOrderLineGoodsReceivingId",
                        column: x => x.inboundOrderLineGoodsReceivingId,
                        principalSchema: "fromKafka_ReaInboundOrder",
                        principalTable: "InboundOrderLineGoodsReceivings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdditionalDescriptions_inboundOrderLineId",
                schema: "fromKafka_ReaInboundOrder",
                table: "AdditionalDescriptions",
                column: "inboundOrderLineId");

            migrationBuilder.CreateIndex(
                name: "IX_InboundOrderLineGoodsReceivings_inboundOrderLineId",
                schema: "fromKafka_ReaInboundOrder",
                table: "InboundOrderLineGoodsReceivings",
                column: "inboundOrderLineId");

            migrationBuilder.CreateIndex(
                name: "IX_InboundOrderLines_inboundOrderId",
                schema: "fromKafka_ReaInboundOrder",
                table: "InboundOrderLines",
                column: "inboundOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_InboundOrderLineShipmentLoadings_inboundOrderLineId",
                schema: "fromKafka_ReaInboundOrder",
                table: "InboundOrderLineShipmentLoadings",
                column: "inboundOrderLineId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivedQuantitys_inboundOrderLineGoodsReceivingId",
                schema: "fromKafka_ReaInboundOrder",
                table: "ReceivedQuantitys",
                column: "inboundOrderLineGoodsReceivingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdditionalDescriptions",
                schema: "fromKafka_ReaInboundOrder");

            migrationBuilder.DropTable(
                name: "InboundOrderLineShipmentLoadings",
                schema: "fromKafka_ReaInboundOrder");

            migrationBuilder.DropTable(
                name: "ReceivedQuantitys",
                schema: "fromKafka_ReaInboundOrder");

            migrationBuilder.DropTable(
                name: "InboundOrderLineGoodsReceivings",
                schema: "fromKafka_ReaInboundOrder");

            migrationBuilder.DropTable(
                name: "InboundOrderLines",
                schema: "fromKafka_ReaInboundOrder");

            migrationBuilder.DropTable(
                name: "InboundOrders",
                schema: "fromKafka_ReaInboundOrder");
        }
    }
}
