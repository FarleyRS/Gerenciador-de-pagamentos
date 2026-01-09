using System.Xml.Linq;
using PagamentosApi.Models;

public static class NFeBuilder
{
    public static string GerarXmlNFe(
        string chave,
        string naturezaOperacao,
        string numero,
        string serie,
        string modelo,
        DateTime dataEmissao,
        Emitente emitente,
        Destinatario destinatario,
        List<ItemNFe> itens,
        TotaisNFe totais,
        PagamentoNFe pagamento,
        string versao = "4.00"
    )
    {
        XNamespace ns = "http://www.portalfiscal.inf.br/nfe";

        var nfe = new XElement(ns + "NFe",
            new XAttribute("xmlns", ns),
            new XElement(ns + "infNFe",
                new XAttribute("Id", "NFe" + chave),
                new XAttribute("versao", versao),

                // -------------------------------------
                // ----------- IDENTIFICAÇÃO -----------
                // -------------------------------------
                new XElement(ns + "ide",
                    new XElement(ns + "cUF", emitente.UFCode),
                    new XElement(ns + "cNF", chave.Substring(35, 8)),
                    new XElement(ns + "natOp", naturezaOperacao),
                    new XElement(ns + "mod", modelo),
                    new XElement(ns + "serie", serie),
                    new XElement(ns + "nNF", numero),
                    new XElement(ns + "dhEmi", dataEmissao.ToString("yyyy-MM-ddTHH:mm:sszzz")),
                    new XElement(ns + "tpNF", 1), // 1 = Saída
                    new XElement(ns + "idDest", 1),
                    new XElement(ns + "cMunFG", emitente.CodigoMunicipio),
                    new XElement(ns + "tpImp", 1),
                    new XElement(ns + "tpEmis", 1),
                    new XElement(ns + "cDV", chave[^1]),
                    new XElement(ns + "tpAmb", 1), // 1=produção, 2=homologação
                    new XElement(ns + "finNFe", 1),
                    new XElement(ns + "indFinal", 0),
                    new XElement(ns + "indPres", 0),
                    new XElement(ns + "procEmi", 0),
                    new XElement(ns + "verProc", "SeuSistema-1.0")
                ),

                // -------------------------------------
                // --------------- EMITENTE -------------
                // -------------------------------------
                new XElement(ns + "emit",
                    new XElement(ns + "CNPJ", emitente.CNPJ),
                    new XElement(ns + "xNome", emitente.Nome),
                    new XElement(ns + "xFant", emitente.Fantasia ?? emitente.Nome),

                    new XElement(ns + "enderEmit",
                        new XElement(ns + "xLgr", emitente.Logradouro),
                        new XElement(ns + "nro", emitente.Numero),
                        new XElement(ns + "xBairro", emitente.Bairro),
                        new XElement(ns + "cMun", emitente.CodigoMunicipio),
                        new XElement(ns + "xMun", emitente.Municipio),
                        new XElement(ns + "UF", emitente.UF),
                        new XElement(ns + "CEP", emitente.CEP),
                        new XElement(ns + "cPais", "1058"),
                        new XElement(ns + "xPais", "Brasil"),
                        new XElement(ns + "fone", emitente.Fone)
                    ),

                    new XElement(ns + "IE", emitente.IE),
                    new XElement(ns + "CRT", emitente.CRT)
                ),

                // -------------------------------------
                // ------------ DESTINATÁRIO ------------
                // -------------------------------------
                new XElement(ns + "dest",
                    new XElement(ns + "CPF", destinatario.CPF),
                    new XElement(ns + "xNome", destinatario.Nome),

                    new XElement(ns + "enderDest",
                        new XElement(ns + "xLgr", destinatario.Logradouro),
                        new XElement(ns + "nro", destinatario.Numero),
                        new XElement(ns + "xBairro", destinatario.Bairro),
                        new XElement(ns + "cMun", destinatario.CodigoMunicipio),
                        new XElement(ns + "xMun", destinatario.Municipio),
                        new XElement(ns + "UF", destinatario.UF),
                        new XElement(ns + "CEP", destinatario.CEP),
                        new XElement(ns + "cPais", "1058"),
                        new XElement(ns + "xPais", "Brasil"),
                        destinatario.Fone != null ? new XElement(ns + "fone", destinatario.Fone) : null
                    ),
                    new XElement(ns + "indIEDest", 9) // não contribuinte
                ),

                // -------------------------------------
                // ----------------- ITENS --------------
                // -------------------------------------
                from item in itens
                select new XElement(ns + "det",
                    new XAttribute("nItem", item.NumeroItem),

                    new XElement(ns + "prod",
                        new XElement(ns + "cProd", item.Codigo),
                        new XElement(ns + "cEAN", item.EAN ?? "SEM GTIN"),
                        new XElement(ns + "xProd", item.Descricao),
                        new XElement(ns + "NCM", item.NCM),
                        new XElement(ns + "CFOP", item.CFOP),
                        new XElement(ns + "uCom", item.Unidade),
                        new XElement(ns + "qCom", item.Quantidade.ToString("0.0000")),
                        new XElement(ns + "vUnCom", item.ValorUnitario.ToString("0.00")),
                        new XElement(ns + "vProd", item.ValorTotal.ToString("0.00")),
                        new XElement(ns + "cEANTrib", item.EAN ?? "SEM GTIN"),
                        new XElement(ns + "uTrib", item.Unidade),
                        new XElement(ns + "qTrib", item.Quantidade.ToString("0.0000")),
                        new XElement(ns + "vUnTrib", item.ValorUnitario.ToString("0.00"))
                    ),

                    new XElement(ns + "imposto",
                        new XElement(ns + "ICMS",
                            new XElement(ns + item.CSOSN != null ? "ICMSSN" + item.CSOSN : "ICMS00",
                                item.CSOSN != null
                                    ? new XElement(ns + "CSOSN", item.CSOSN)
                                    : new XElement(ns + "CST", item.CST),
                                new XElement(ns + "orig", 0),
                                new XElement(ns + "vBC", item.BaseCalculo.ToString("0.00")),
                                new XElement(ns + "pICMS", item.AliquotaICMS.ToString("0.00")),
                                new XElement(ns + "vICMS", item.ValorICMS.ToString("0.00"))
                            )
                        ),
                        new XElement(ns + "PIS",
                            new XElement(ns + "PISAliq",
                                new XElement(ns + "CST", "01"),
                                new XElement(ns + "vBC", item.ValorTotal.ToString("0.00")),
                                new XElement(ns + "pPIS", "0.65"),
                                new XElement(ns + "vPIS", (item.ValorTotal * 0.0065m).ToString("0.00"))
                            )
                        ),
                        new XElement(ns + "COFINS",
                            new XElement(ns + "COFINSAliq",
                                new XElement(ns + "CST", "01"),
                                new XElement(ns + "vBC", item.ValorTotal.ToString("0.00")),
                                new XElement(ns + "pCOFINS", "3.00"),
                                new XElement(ns + "vCOFINS", (item.ValorTotal * 0.03m).ToString("0.00"))
                            )
                        )
                    )
                ),

                // -------------------------------------
                // ----------------- TOTAL --------------
                // -------------------------------------
                new XElement(ns + "total",
                    new XElement(ns + "ICMSTot",
                        new XElement(ns + "vBC", totais.vBC.ToString("0.00")),
                        new XElement(ns + "vICMS", totais.vICMS.ToString("0.00")),
                        new XElement(ns + "vProd", totais.vProd.ToString("0.00")),
                        new XElement(ns + "vNF", totais.vNF.ToString("0.00"))
                    )
                ),

                // -------------------------------------
                // ------------ PAGAMENTO ---------------
                // -------------------------------------
                new XElement(ns + "pag",
                    new XElement(ns + "detPag",
                        new XElement(ns + "tPag", pagamento.FormaPagamento),
                        new XElement(ns + "vPag", pagamento.Valor.ToString("0.00"))
                    )
                )
            ) // fim do infNFe
        ); // fim o NFe

        return nfe.ToString();
    }
}

public class Emitente
{
    public string CNPJ { get; set; }
    public string Nome { get; set; }
    public string Fantasia { get; set; }
    public string IE { get; set; }
    public string UF { get; set; }
    public int UFCode { get; set; }
    public string CEP { get; set; }
    public string Municipio { get; set; }
    public int CodigoMunicipio { get; set; }
    public string Logradouro { get; set; }
    public string Numero { get; set; }
    public string Bairro { get; set; }
    public string Fone { get; set; }
    public int CRT { get; set; }
}

public class Destinatario
{
    public string CPF { get; set; }
    public string Nome { get; set; }
    public string Logradouro { get; set; }
    public string Numero { get; set; }
    public string Bairro { get; set; }
    public string CEP { get; set; }
    public string Municipio { get; set; }
    public int CodigoMunicipio { get; set; }
    public string UF { get; set; }
    public string Fone { get; set; }
}

public class ItemNFe
{
    public int NumeroItem { get; set; }
    public string Codigo { get; set; }
    public string EAN { get; set; }
    public string Descricao { get; set; }
    public string NCM { get; set; }
    public string CFOP { get; set; }
    public string Unidade { get; set; }
    public decimal Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }
    public decimal ValorTotal { get; set; }
    public string CST { get; set; }
    public string CSOSN { get; set; }
    public decimal AliquotaICMS { get; set; }
    public decimal BaseCalculo { get; set; }
    public decimal ValorICMS { get; set; }
}

public class TotaisNFe
{
    public decimal vBC { get; set; }
    public decimal vICMS { get; set; }
    public decimal vProd { get; set; }
    public decimal vNF { get; set; }
}

public class PagamentoNFe
{
    public string FormaPagamento { get; set; }
    public decimal Valor { get; set; }
}


public class NFeXmlBuilder
{
    public XDocument BuildNFeXml(Invoice invoice, Payment payment, Customer customer)
    {
        var xml = new XDocument(
            new XElement("NFe",
                new XElement("infNFe",
                    new XAttribute("versao", "4.00"),

                    new XElement("ide",
                        new XElement("cUF", "52"),                      // GO
                        new XElement("natOp", "Venda de serviço"),
                        new XElement("mod", invoice.Model),
                        new XElement("serie", invoice.Series),
                        new XElement("nNF", invoice.Number),
                        new XElement("dhEmi", DateTime.UtcNow.ToString("s") + "-03:00"),
                        new XElement("tpNF", "1"),                      // Saída
                        new XElement("idDest", "1"),
                        new XElement("tpImp", "1"),
                        new XElement("tpEmis", "1"),
                        new XElement("cDV", "0"),
                        new XElement("tpAmb", "2"),                      // Homologação
                        new XElement("finNFe", "1"),
                        new XElement("indFinal", "1"),
                        new XElement("indPres", "1"),
                        new XElement("procEmi", "0"),
                        new XElement("verProc", "1.0")
                    ),

                    new XElement("emit",
                        new XElement("CNPJ", "12345678000195"),
                        new XElement("xNome", "EMPRESA TESTE LTDA"),
                        new XElement("enderEmit",
                            new XElement("xLgr", "Rua Teste"),
                            new XElement("nro", "100"),
                            new XElement("xBairro", "Centro"),
                            new XElement("cMun", "5200050"),
                            new XElement("xMun", "Acreúna"),
                            new XElement("UF", "GO"),
                            new XElement("CEP", "75960000"),
                            new XElement("cPais", "1058"),
                            new XElement("xPais", "Brasil")
                        ),
                        new XElement("IE", "1234567890")
                    ),

                    new XElement("dest",
                        new XElement("CPF", customer.Cpf),
                        new XElement("xNome", customer.Name),
                        new XElement("enderDest",
                            new XElement("xLgr", "Rua Cliente"),
                            new XElement("nro", "1"),
                            new XElement("xBairro", "Centro"),
                            new XElement("cMun", "5200050"),
                            new XElement("xMun", "Acreúna"),
                            new XElement("UF", "GO"),
                            new XElement("CEP", "75960000")
                        )
                    ),

                    new XElement("det",
                        new XAttribute("nItem", "1"),
                        new XElement("prod",
                            new XElement("cProd", invoice.Id),
                            new XElement("cEAN", "SEM GTIN"),
                            new XElement("xProd", invoice.Description),
                            new XElement("NCM", "00000000"),
                            new XElement("CFOP", "5102"),
                            new XElement("uCom", "UN"),
                            new XElement("qCom", "1"),
                            new XElement("vUnCom", invoice.Amount),
                            new XElement("vProd", invoice.Amount)
                        ),
                        new XElement("imposto",
                            new XElement("ICMS",
                                new XElement("ICMS00",
                                    new XElement("orig", "0"),
                                    new XElement("CST", "00"),
                                    new XElement("vBC", invoice.Amount),
                                    new XElement("pICMS", "18.00"),
                                    new XElement("vICMS", Math.Round(invoice.Amount * 0.18m, 2))
                                )
                            )
                        )
                    ),

                    new XElement("total",
                        new XElement("ICMSTot",
                            new XElement("vBC", invoice.Amount),
                            new XElement("vICMS", Math.Round(invoice.Amount * 0.18m, 2)),
                            new XElement("vNF", invoice.Amount)
                        )
                    ),

                    new XElement("pag",
                        new XElement("detPag",
                            new XElement("tPag", "03"),            // 03 = Pix
                            new XElement("vPag", invoice.Amount)
                        )
                    )
                )
            )
        );

        return xml;
    }
}
