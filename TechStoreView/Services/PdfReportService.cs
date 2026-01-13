using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TechStoreModel.Models.Products;
using TechStoreModel.Models.Purchases;

namespace TechStore.Services;

public class PdfReportService
{
    public byte[] GeneratePurchasesByUserReport(List<PurchasesByUserReport> data, DateTime startDate, DateTime endDate)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header()
                    .Text("Relatório de Compras por Usuário")
                    .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(column =>
                    {
                        column.Spacing(5);

                        column.Item().Text($"Período: {startDate:dd/MM/yyyy} até {endDate:dd/MM/yyyy}")
                            .FontSize(12).FontColor(Colors.Grey.Darken2);

                        column.Item().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(80);
                                columns.RelativeColumn();
                                columns.ConstantColumn(120);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("ID Usuário").Bold();
                                header.Cell().Element(CellStyle).Text("Nome do Usuário").Bold();
                                header.Cell().Element(CellStyle).Text("Quantidade de Compras").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.DefaultTextStyle(x => x.SemiBold())
                                        .PaddingVertical(5)
                                        .BorderBottom(1)
                                        .BorderColor(Colors.Black);
                                }
                            });

                            foreach (var item in data)
                            {
                                table.Cell().Element(CellStyle).Text(item.UserId.ToString());
                                table.Cell().Element(CellStyle).Text(item.UserName);
                                table.Cell().Element(CellStyle).Text(item.PurchaseCount.ToString());

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.BorderBottom(1)
                                        .BorderColor(Colors.Grey.Lighten2)
                                        .PaddingVertical(5);
                                }
                            }
                        });

                        column.Item().PaddingTop(10).Text($"Total de usuários: {data.Count}")
                            .FontSize(12).Bold();
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] GenerateMissingStockReport(List<Product> products)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header()
                    .Text("Relatório de Produtos Fora de Estoque")
                    .SemiBold().FontSize(20).FontColor(Colors.Red.Medium);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(column =>
                    {
                        column.Spacing(5);

                        column.Item().Text($"Data de geração: {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(12).FontColor(Colors.Grey.Darken2);

                        column.Item().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(60);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                                columns.ConstantColumn(100);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("ID").Bold();
                                header.Cell().Element(CellStyle).Text("Nome").Bold();
                                header.Cell().Element(CellStyle).Text("Descrição").Bold();
                                header.Cell().Element(CellStyle).Text("Preço").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.DefaultTextStyle(x => x.SemiBold())
                                        .PaddingVertical(5)
                                        .BorderBottom(1)
                                        .BorderColor(Colors.Black);
                                }
                            });

                            foreach (var product in products)
                            {
                                table.Cell().Element(CellStyle).Text(product.Id.ToString());
                                table.Cell().Element(CellStyle).Text(product.Name);
                                table.Cell().Element(CellStyle).Text(product.Description);
                                table.Cell().Element(CellStyle).Text($"R$ {product.Price:F2}");

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.BorderBottom(1)
                                        .BorderColor(Colors.Grey.Lighten2)
                                        .PaddingVertical(5);
                                }
                            }
                        });

                        column.Item().PaddingTop(10).Text($"Total de produtos fora de estoque: {products.Count}")
                            .FontSize(12).Bold().FontColor(Colors.Red.Medium);
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] GeneratePurchasesByDateReport(List<PurchasesByDateReport> data, DateTime startDate, DateTime endDate)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header()
                    .Text("Relatório de Vendas por Data")
                    .SemiBold().FontSize(20).FontColor(Colors.Green.Medium);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(column =>
                    {
                        column.Spacing(5);

                        column.Item().Text($"Período: {startDate:dd/MM/yyyy} até {endDate:dd/MM/yyyy}")
                            .FontSize(12).FontColor(Colors.Grey.Darken2);

                        column.Item().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.ConstantColumn(150);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Data").Bold();
                                header.Cell().Element(CellStyle).Text("Valor Total de Vendas").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.DefaultTextStyle(x => x.SemiBold())
                                        .PaddingVertical(5)
                                        .BorderBottom(1)
                                        .BorderColor(Colors.Black);
                                }
                            });

                            decimal totalSum = 0;
                            foreach (var item in data)
                            {
                                table.Cell().Element(CellStyle).Text(item.Date.ToString("dd/MM/yyyy"));
                                table.Cell().Element(CellStyle).AlignRight().Text($"R$ {item.TotalValue:F2}");
                                totalSum += item.TotalValue;

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.BorderBottom(1)
                                        .BorderColor(Colors.Grey.Lighten2)
                                        .PaddingVertical(5);
                                }
                            }

                            // Add total row
                            table.Cell().Element(TotalCellStyle).Text("TOTAL GERAL").Bold();
                            table.Cell().Element(TotalCellStyle).AlignRight().Text($"R$ {totalSum:F2}").Bold();

                            static IContainer TotalCellStyle(IContainer container)
                            {
                                return container.BorderTop(2)
                                    .BorderColor(Colors.Black)
                                    .PaddingVertical(8)
                                    .Background(Colors.Grey.Lighten3);
                            }
                        });
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
            });
        });

        return document.GeneratePdf();
    }
}
