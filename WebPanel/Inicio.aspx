<%@ Page Title="Inicio" Language="VB" MasterPageFile="~/Site.master" CodeBehind="Inicio.aspx.vb" Inherits="WebPanel.Inicio" %>

<asp:Content ID="ContenidoInicio" ContentPlaceHolderID="Contenido" runat="server">

    <div class="page-head">
        <div>
            <p class="eyebrow">Resumen operativo</p>
            <h1>Bandeja de propuestas</h1>
            <p class="lede">Vista general del flujo de propuestas de inversión, leída desde <code>dbo.vwPropuestaDetalle</code>.</p>
        </div>
        <div class="page-actions">
            <a class="btn btn-ghost" href="Propuestas.aspx">Ver bandeja</a>
            <a class="btn btn-primary" href="PropuestaNueva.aspx">+ Nueva propuesta</a>
        </div>
    </div>

    <div class="kpis">
        <article class="kpi">
            <span class="kpi-label">Propuestas totales</span>
            <strong class="kpi-value"><asp:Label ID="lblTotal" runat="server" /></strong>
            <span class="kpi-foot">Histórico completo</span>
        </article>
        <article class="kpi kpi-warn">
            <span class="kpi-label">Pendientes</span>
            <strong class="kpi-value"><asp:Label ID="lblPendientes" runat="server" /></strong>
            <span class="kpi-foot">Incluye &quot;En revisión&quot;</span>
        </article>
        <article class="kpi kpi-ok">
            <span class="kpi-label">Aprobadas</span>
            <strong class="kpi-value"><asp:Label ID="lblAprobadas" runat="server" /></strong>
            <span class="kpi-foot"><asp:Label ID="lblMontoAprobado" runat="server" /> aprobados</span>
        </article>
        <article class="kpi">
            <span class="kpi-label">Monto en cartera</span>
            <strong class="kpi-value"><asp:Label ID="lblMonto" runat="server" /></strong>
            <span class="kpi-foot">Equivalente en CLP</span>
        </article>
    </div>

    <div class="grid-2">

        <section class="card">
            <div class="card-head">
                <h2>Distribución por estado</h2>
                <span class="muted">Sobre el total de propuestas</span>
            </div>

            <ul class="barras">
                <asp:Repeater ID="rptDistribucion" runat="server">
                    <ItemTemplate>
                        <li>
                            <div class="barra-top">
                                <span class='badge <%# Eval("clase") %>'><%#: Eval("nombre") %></span>
                                <span class="muted"><%# Eval("cantidad") %> · <%# Eval("montoTexto") %></span>
                            </div>
                            <div class="barra"><span class='<%# Eval("claseBarra") %>' style='width: <%# Eval("porcentaje") %>%;'></span></div>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>
        </section>

        <section class="card">
            <div class="card-head">
                <h2>Últimas solicitudes</h2>
                <a class="link" href="Propuestas.aspx">Ver todas</a>
            </div>

            <table class="tabla tabla-compacta">
                <thead>
                    <tr>
                        <th>Solicitud</th>
                        <th>Cliente</th>
                        <th class="num">Monto</th>
                        <th>Estado</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptUltimas" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <a class="link" href='PropuestaDetalle.aspx?id=<%# Eval("idPropuesta") %>'>#<%# Eval("idPropuesta") %></a>
                                    <br /><small class="muted"><%# Eval("fechaTexto") %></small>
                                </td>
                                <td>
                                    <%#: Eval("nombreCliente") %>
                                    <br /><small class="muted"><%#: Eval("numeroCuenta") %></small>
                                </td>
                                <td class="num"><%# Eval("montoTexto") %></td>
                                <td><span class='badge <%# Eval("clase") %>'><%#: Eval("estado") %></span></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </section>

    </div>

</asp:Content>
