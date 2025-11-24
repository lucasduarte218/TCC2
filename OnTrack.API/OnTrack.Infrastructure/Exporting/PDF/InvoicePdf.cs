using OnTrack.Domain.Enums;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Reflection;
using static QuestPDF.Helpers.Colors;


namespace OnTrack.Infrastructure.Exporting.PDF;

public class InvoicePdf(InvoicePdfModel model) : IDocument
{
    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container
            .Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));
                page.Background();

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().AlignCenter().Text(txt =>
                {
                    txt.Span(DateTimeOffset.UtcNow.ToLocalTime().AsDate()).SemiBold();
                    txt.Span(" · ");
                    txt.Span(model.Company.Name);
                });
            });
    }
    decimal Subtotal() =>
        model.Entries.Sum(e => e.Type == EntryType.Credit ? -e.Amount : e.Amount);
    decimal TotalPayments() => model.InvoicePayments.Sum(p => p.Amount);
    decimal Remaining() => Math.Max(Subtotal() - TotalPayments(), 0);

    private Color GetColor() => Color.FromHex("#FF4A01");

    void ComposeHeader(IContainer c)
    {
        c.Column(col =>
        {
            col.Item().Row(row =>
            {
                // Esquerda: logo + infos da empresa (hardcoded)
                row.RelativeItem().Row(r2 =>
                {
                    //r2.ConstantItem(48)
                    //.Height(48)
                    //.Background(GetColor())
                    //.CornerRadius(24)
                    //.AlignMiddle()
                    //.AlignCenter();                    

                    r2.ConstantItem(48)
                      .Height(48)
                      .Element(c =>
                    {
                        if (BrandingAssets.LogoBytes is { Length: > 0 })
                            c.AlignMiddle()
                             .AlignCenter()
                             .Image(BrandingAssets.LogoBytes)
                             .FitArea();
                        else
                            c.Background(GetColor())
                             .CornerRadius(24)
                             .AlignMiddle()
                             .AlignCenter();
                    });

                    r2.RelativeItem().PaddingLeft(12).Column(cc =>
                    {
                        cc.Item().Text("Vai Vuado Entregas").SemiBold().FontSize(18).FontColor(GetColor());
                        //cc.Item().Text("+55 85 98167-0499").FontSize(9).FontColor(GetColor());
                        //cc.Item().Text("+55 85 98167-0499").FontSize(9).FontColor(GetColor());
                    });
                });

                // Direita: endereço/identificação fiscal da empresa
                row.ConstantItem(220).AlignRight().Column(rc =>
                {
                    rc.Item().Text("Endereço").SemiBold().FontSize(10);
                    rc.Item().Text("Rua 218, 180 – Nova Metrópole, Caucaia-CE").FontSize(9);
                    rc.Item().Text("CNPJ 47.096.692/0001-87").FontSize(9);
                    // Futuro: QR Code de pagamento aqui
                });
            });

            // Card com 3 colunas (como a imagem)
            col.Item().PaddingTop(14).Border(1).BorderColor(Colors.Grey.Lighten3).CornerRadius(12).Padding(14).Row(r =>
            {
                // Coluna 1: Conta para (cliente)
                r.RelativeItem().Column(c1 =>
                {
                    c1.Item().Text("Conta para").SemiBold().FontSize(10).FontColor(Colors.Grey.Darken2);
                    c1.Item().Text(model.Company.Name).FontSize(11).SemiBold();
                    c1.Item().Text(model.Company.Address.ToFriendly()).FontSize(9).FontColor(Colors.Grey.Darken1);
                    c1.Item().Text(model.Company.Phone).FontSize(9).FontColor(Colors.Grey.Darken1);
                });

                // Coluna 2: Número / Data / Vencimento
                r.RelativeItem().Column(c2 =>
                {
                    c2.Item().Text("Número da fatura").SemiBold().FontSize(10).FontColor(GetColor());
                    c2.Item().Text($"#{model.Invoice.InvoiceId}").FontSize(11).SemiBold();
                    c2.Item().PaddingTop(6).Text("Emitida em").SemiBold().FontSize(10).FontColor(GetColor());
                    c2.Item().Text(model.Invoice.CreatedAt.AsDateOnly()).FontSize(10);
                    c2.Item().PaddingTop(6).Text("Vencimento").SemiBold().FontSize(10).FontColor(GetColor());
                    c2.Item().Text(model.Invoice.DueDate.AsDateOnly()).FontSize(10);
                });

                // Coluna 3: Valor (destaque em laranja)
                r.ConstantItem(220).AlignRight().Column(c3 =>
                {
                    c3.Item().AlignRight().Text("Valor da fatura (BRL)").FontSize(10).FontColor(GetColor());
                    c3.Item().AlignRight().Text(Subtotal().AsBRL()).FontSize(24).Bold().FontColor(GetColor());
                });
            });
        });
    }


    void ComposeContent(IContainer c)
    {
        c.Column(col =>
        {
            // Cabeçalho da lista
            col.Item().PaddingTop(16).Text("Detalhamento").SemiBold().FontSize(10).FontColor(GetColor());

            // Tabela
            col.Item().PaddingTop(6).Element(ComposeLinesTable);

            // Card de totais/pagamentos (igual à imagem: Subtotal, Pagamentos linha a linha, Total = saldo remanescente)
            col.Item().PaddingTop(12).Element(ComposeTotalsCard);
        });
    }


    void ComposeLinesTable(IContainer c)
    {
        c.Table(t =>
        {
            t.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(8); // Item detail (subtipo + descrição)
                cols.RelativeColumn(2); // Data
                cols.RelativeColumn(2); // Valor
            });

            // Header estilo leve
            t.Header(h =>
            {
                h.Cell().Element(HCell).Text("ITEM / DETALHE");
                h.Cell().Element(HCell).Text("DATA");
                h.Cell().Element(HCell).AlignRight().Text("VALOR");
                static IContainer HCell(IContainer x) =>
                    x.DefaultTextStyle(s => s.SemiBold().FontColor(Colors.Grey.Darken2))
                     .PaddingVertical(6)
                     .BorderBottom(1)
                     .BorderColor(Grey.Lighten2);
            });

            var i = 0;
            foreach (var line in model.Entries)
            {
                Color zebra = (i++ % 2) == 1 ? Grey.Lighten3 : Transparent;

                // Coluna 1: Subtipo (bold) + descrição (cinza) numa mesma célula                
                t.Cell()
                 .Background(zebra) 
                 .CornerRadiusBottomLeft(4)
                 .CornerRadiusTopLeft(4)
                 .PaddingVertical(8)
                 .PaddingLeft(8)
                 .Column(cc =>
                {
                    cc.Item()
                      .Text(line.SubType.ToFriendly())
                      .SemiBold()
                      .FontSize(10);

                    if (!string.IsNullOrWhiteSpace(line.Description))
                        cc.Item().Text(line.Description).FontSize(9).FontColor(Colors.Grey.Darken1);
                });

                // Coluna 2: Data
                t.Cell()
                 .Background(zebra)
                 .AlignLeft()
                 .PaddingVertical(8)
                 .Text(line.CreatedAt.AsDateOnly())
                 .FontSize(10);

                // Coluna 3: Valor (direita)
                var signed = line.Type == EntryType.Credit ? -line.Amount : line.Amount;
                t.Cell()
                 .Background(zebra)
                  .CornerRadiusTopRight(4)
                 .CornerRadiusBottomRight(4)
                 .AlignRight()
                 .PaddingVertical(8)
                 .PaddingRight(8)
                 .Text(signed.AsBRL())
                 .FontSize(10);
            }
        });
    }

    void ComposeTotalsCard(IContainer c)
    {
        var subtotal = Subtotal();
        var pagos = TotalPayments();
        var saldo = Remaining();

        c.Row(r =>
        {
            r.RelativeItem(); // empurra para a direita

            r.ConstantItem(320).Border(1).BorderColor(Colors.Grey.Lighten3).CornerRadius(12).Padding(12).Column(sum =>
            {
                // Subtotal
                sum.Item().Row(rr =>
                {
                    rr.RelativeItem().Text("Subtotal").FontSize(10);
                    rr.ConstantItem(140).AlignRight().Text(subtotal.AsBRL()).FontSize(10);
                });

                // Pagamentos (linha a linha)
                if (model.InvoicePayments.Count != 0)
                {
                    foreach (var p in model.InvoicePayments)
                    {
                        sum.Item().Row(rr =>
                        {
                            string label = $"{p.Method.ToFriendly()} ({(p.PaymentDate ?? p.CreatedAt).AsDateOnly()})";
                            rr.RelativeItem().Text(label).FontSize(10);
                            rr.ConstantItem(140).AlignRight().Text("-" + p.Amount.AsBRL()).FontSize(10).FontColor(Colors.Grey.Darken1);
                        });
                    }
                }

                // Separador
                sum.Item().PaddingTop(6).BorderTop(1).BorderColor(Grey.Lighten2);

                // Total (saldo remanescente) em destaque
                sum.Item().PaddingTop(6).Row(rr =>
                {
                    rr.RelativeItem().Text("Total").SemiBold().FontSize(11);
                    rr.ConstantItem(140).AlignRight().Text(saldo.AsBRL())
                      .FontSize(12).Bold().FontColor(saldo > 0 ? GetColor() : Green.Medium);
                });
            });
        });
    }    
}

