<%@ Page Title="Propuestas" Language="VB" MasterPageFile="~/Site.master" CodeBehind="Propuestas.aspx.vb" Inherits="WebPanel.Propuestas" %>

<asp:Content ID="ContenidoPropuestas" ContentPlaceHolderID="Contenido" runat="server">

    <div class="page-head">
        <div>
            <p class="eyebrow">Bandeja</p>
            <h1>Propuestas de inversión</h1>
            <p class="lede">Filtra en SQL, pagina en la grilla y entra al detalle para aprobar o rechazar.</p>
        </div>
        <div class="page-actions">
            <a class="btn btn-primary" href="PropuestaNueva.aspx">+ Nueva propuesta</a>
        </div>
    </div>

    <section class="card filtros-card">
        <div class="filtros">
            <div class="campo">
                <label>Buscar</label>
                <asp:TextBox ID="txtTexto" runat="server" CssClass="input" placeholder="Nombre, RUT o cuenta" />
            </div>
            <div class="campo">
                <label>Estado</label>
                <asp:DropDownList ID="ddlEstado" runat="server" CssClass="input" />
            </div>
            <div class="campo">
                <label>Desde</label>
                <asp:TextBox ID="txtDesde" runat="server" TextMode="Date" CssClass="input" />
            </div>
            <div class="campo">
                <label>Hasta</label>
                <asp:TextBox ID="txtHasta" runat="server" TextMode="Date" CssClass="input" />
            </div>
            <div class="filtros-acciones">
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-primary" OnClick="btnBuscar_Click" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-ghost" OnClick="btnLimpiar_Click" CausesValidation="false" />
            </div>
        </div>
    </section>

    <section class="card">
        <div class="card-head">
            <h2>Resultados</h2>
            <span class="muted"><asp:Label ID="lblConteo" runat="server" /></span>
        </div>

        <asp:GridView ID="gvPropuestas" runat="server"
            AutoGenerateColumns="False"
            CssClass="tabla grilla"
            GridLines="None"
            AllowPaging="True"
            AllowSorting="True"
            PageSize="12"
            OnPageIndexChanging="gvPropuestas_PageIndexChanging"
            OnSorting="gvPropuestas_Sorting"
            OnRowDataBound="gvPropuestas_RowDataBound">
            <PagerSettings Mode="NumericFirstLast" FirstPageText="«" LastPageText="»" PageButtonCount="5" />
            <PagerStyle CssClass="pager" />
            <Columns>
                <asp:HyperLinkField DataTextField="idPropuesta"
                    DataNavigateUrlFields="idPropuesta"
                    DataNavigateUrlFormatString="PropuestaDetalle.aspx?id={0}"
                    HeaderText="ID" SortExpression="idPropuesta"
                    ItemStyle-CssClass="col-id" />
                <asp:BoundField DataField="nombreCliente" HeaderText="Cliente" SortExpression="nombreCliente" />
                <asp:BoundField DataField="rutCliente" HeaderText="RUT" />
                <asp:BoundField DataField="numeroCuenta" HeaderText="Cuenta" SortExpression="numeroCuenta" />
                <asp:BoundField DataField="tipoProducto" HeaderText="Producto" SortExpression="tipoProducto" />
                <asp:BoundField DataField="monto" HeaderText="Monto" DataFormatString="{0:N0}"
                    SortExpression="monto" ItemStyle-CssClass="num" />
                <asp:TemplateField HeaderText="Estado" SortExpression="estado">
                    <ItemTemplate>
                        <asp:Label ID="lblEstado" runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="fechaSolicitud" HeaderText="Fecha"
                    DataFormatString="{0:dd-MM-yyyy}" SortExpression="fechaSolicitud" />
                <asp:TemplateField HeaderText="">
                    <ItemTemplate>
                        <a class="link" href='PropuestaDetalle.aspx?id=<%# Eval("idPropuesta") %>'>Ver</a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div class="vacio">
                    <strong>Sin resultados</strong>
                    <p>Prueba con otro texto, otro estado o un rango de fechas mas amplio.</p>
                </div>
            </EmptyDataTemplate>
        </asp:GridView>
    </section>

</asp:Content>
