<%@ Page Title="Detalle" Language="VB" MasterPageFile="~/Site.master" CodeBehind="PropuestaDetalle.aspx.vb" Inherits="WebPanel.PropuestaDetalle" %>

<asp:Content ID="ContenidoDetalle" ContentPlaceHolderID="Contenido" runat="server">

    <asp:Panel ID="pnlNoExiste" runat="server" CssClass="alerta alerta-error" Visible="false">
        <strong>No encontramos esa propuesta.</strong>
        <a class="link" href="Propuestas.aspx">Volver a la bandeja</a>.
    </asp:Panel>

    <asp:Panel ID="pnlDetalle" runat="server" Visible="false">

        <div class="page-head">
            <div>
                <p class="eyebrow">Propuesta #<asp:Label ID="lblId" runat="server" /></p>
                <h1><asp:Label ID="lblCliente" runat="server" /></h1>
                <p class="lede"><asp:Label ID="lblProducto" runat="server" /> · cuenta <asp:Label ID="lblCuenta" runat="server" /></p>
            </div>
            <div class="page-actions">
                <asp:Label ID="lblEstado" runat="server" CssClass="badge badge-lg" />
                <a class="btn btn-ghost" href="Propuestas.aspx">Volver</a>
            </div>
        </div>

        <asp:Panel ID="pnlOk" runat="server" CssClass="alerta alerta-exito" Visible="false">
            <asp:Label ID="lblOk" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlError" runat="server" CssClass="alerta alerta-error" Visible="false">
            <asp:Label ID="lblError" runat="server" />
        </asp:Panel>

        <div class="detalle-grid">

            <section class="card">
                <div class="card-head"><h2>Datos de la solicitud</h2></div>
                <dl class="datos">
                    <div><dt>Monto</dt><dd class="destacado"><asp:Label ID="lblMonto" runat="server" /></dd></div>
                    <div><dt>Monto en CLP</dt><dd><asp:Label ID="lblMontoClp" runat="server" /></dd></div>
                    <div><dt>Plazo</dt><dd><asp:Label ID="lblPlazo" runat="server" /></dd></div>
                    <div><dt>Tasa anual</dt><dd><asp:Label ID="lblTasa" runat="server" /></dd></div>
                    <div><dt>Asesor</dt><dd><asp:Label ID="lblAsesor" runat="server" /></dd></div>
                    <div><dt>Solicitud</dt><dd><asp:Label ID="lblFechaSolicitud" runat="server" /></dd></div>
                    <div><dt>Resolución</dt><dd><asp:Label ID="lblFechaResolucion" runat="server" /></dd></div>
                    <div><dt>Resuelto por</dt><dd><asp:Label ID="lblUsuarioResolucion" runat="server" /></dd></div>
                </dl>
            </section>

            <section class="card">
                <div class="card-head"><h2>Cliente</h2></div>
                <dl class="datos">
                    <div><dt>Nombre</dt><dd><asp:Label ID="lblNombreCliente" runat="server" /></dd></div>
                    <div><dt>RUT</dt><dd><asp:Label ID="lblRut" runat="server" /></dd></div>
                    <div><dt>Segmento</dt><dd><asp:Label ID="lblSegmento" runat="server" /></dd></div>
                    <div><dt>Ejecutivo</dt><dd><asp:Label ID="lblEjecutivo" runat="server" /></dd></div>
                    <div><dt>Email</dt><dd><asp:Label ID="lblEmail" runat="server" /></dd></div>
                    <div><dt>Cuenta</dt><dd><asp:Label ID="lblNumeroCuenta" runat="server" /></dd></div>
                    <div><dt>Tipo / moneda</dt><dd><asp:Label ID="lblTipoCuenta" runat="server" /></dd></div>
                    <div><dt>Saldo cuenta</dt><dd><asp:Label ID="lblSaldo" runat="server" /></dd></div>
                </dl>
            </section>

        </div>

        <section class="card">
            <div class="card-head"><h2>Observación</h2></div>
            <p class="observacion"><asp:Label ID="lblObservacion" runat="server" /></p>
        </section>

        <asp:Panel ID="pnlResolucion" runat="server" CssClass="card">
            <div class="card-head">
                <h2>Resolver propuesta</h2>
                <span class="muted">Actualiza el estado y deja auditoría en una transacción</span>
            </div>
            <div class="campo">
                <label>Comentario</label>
                <asp:TextBox ID="txtComentario" runat="server" CssClass="input" TextMode="MultiLine" Rows="3"
                    placeholder="Motivo de la decisión (obligatorio al rechazar)" />
            </div>
            <div class="acciones-form">
                <asp:Button ID="btnRechazar" runat="server" Text="Rechazar" CssClass="btn btn-danger"
                    OnClick="btnRechazar_Click" CausesValidation="false" />
                <asp:Button ID="btnAprobar" runat="server" Text="Aprobar" CssClass="btn btn-ok"
                    OnClick="btnAprobar_Click" CausesValidation="false" />
            </div>
        </asp:Panel>

        <section class="card">
            <div class="card-head">
                <h2>Historial</h2>
                <span class="muted">dbo.AuditoriaPropuesta</span>
            </div>

            <ul class="timeline">
                <asp:Repeater ID="rptAuditoria" runat="server">
                    <ItemTemplate>
                        <li>
                            <span class="timeline-dot"></span>
                            <div class="timeline-body">
                                <div class="timeline-top">
                                    <strong><%#: Eval("accion") %></strong>
                                    <span class="muted"><%# Eval("fechaTexto") %></span>
                                </div>
                                <p>
                                    <span class='badge <%# Eval("claseAnterior") %>'><%#: Eval("estadoAnterior") %></span>
                                    <span class="flecha">→</span>
                                    <span class='badge <%# Eval("claseNuevo") %>'><%#: Eval("estadoNuevo") %></span>
                                </p>
                                <p class="muted"><%#: Eval("usuario") %> · <%#: Eval("comentario") %></p>
                            </div>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>

            <asp:Label ID="lblSinAuditoria" runat="server" CssClass="muted"
                Text="Sin movimientos registrados." Visible="false" />
        </section>

    </asp:Panel>

</asp:Content>
