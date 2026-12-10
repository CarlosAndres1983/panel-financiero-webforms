<%@ Page Title="Nueva propuesta" Language="VB" MasterPageFile="~/Site.master" CodeBehind="PropuestaNueva.aspx.vb" Inherits="WebPanel.PropuestaNueva" %>

<asp:Content ID="ContenidoNueva" ContentPlaceHolderID="Contenido" runat="server">

    <div class="page-head">
        <div>
            <p class="eyebrow">Alta</p>
            <h1>Nueva propuesta</h1>
            <p class="lede">Valida en el navegador y vuelve a validar en el servidor. El INSERT viaja con parámetros.</p>
        </div>
        <div class="page-actions">
            <a class="btn btn-ghost" href="Propuestas.aspx">Volver a la bandeja</a>
        </div>
    </div>

    <asp:Panel ID="pnlError" runat="server" CssClass="alerta alerta-error" Visible="false">
        <asp:Label ID="lblError" runat="server" />
    </asp:Panel>

    <section class="card">
        <div class="card-head">
            <h2>Datos de la solicitud</h2>
            <span class="muted">La cuenta define cliente y moneda</span>
        </div>

        <div class="form-grid">

            <div class="campo campo-full">
                <label>Cuenta <span class="req">*</span></label>
                <asp:DropDownList ID="ddlCuenta" runat="server" CssClass="input" />
                <asp:RequiredFieldValidator ID="valCuenta" runat="server" ControlToValidate="ddlCuenta"
                    ErrorMessage="Selecciona una cuenta." CssClass="error-campo" Display="Dynamic" />
                <span class="ayuda">Solo se listan cuentas activas.</span>
            </div>

            <div class="campo">
                <label>Producto <span class="req">*</span></label>
                <asp:DropDownList ID="ddlProducto" runat="server" CssClass="input">
                    <asp:ListItem Text="Acciones" Value="ACCIONES" />
                    <asp:ListItem Text="Fondos mutuos" Value="FONDOS_MUTUOS" />
                    <asp:ListItem Text="Renta fija" Value="RENTA_FIJA" />
                    <asp:ListItem Text="Depósito a plazo" Value="DEPOSITO_PLAZO" />
                    <asp:ListItem Text="Mixto" Value="MIXTO" />
                </asp:DropDownList>
            </div>

            <div class="campo">
                <label>Estado inicial <span class="req">*</span></label>
                <asp:DropDownList ID="ddlEstado" runat="server" CssClass="input" />
            </div>

            <div class="campo">
                <label>Monto <span class="req">*</span></label>
                <asp:TextBox ID="txtMonto" runat="server" CssClass="input" TextMode="Number" min="0" step="0.01" placeholder="1500000" />
                <asp:RequiredFieldValidator ID="valMonto" runat="server" ControlToValidate="txtMonto"
                    ErrorMessage="Ingresa el monto." CssClass="error-campo" Display="Dynamic" />
                <asp:RegularExpressionValidator ID="regMonto" runat="server" ControlToValidate="txtMonto"
                    ValidationExpression="^\d+([.,]\d{1,2})?$"
                    ErrorMessage="Monto inválido: usa solo números." CssClass="error-campo" Display="Dynamic" />
                <span class="ayuda">Sin separadores de miles. Ej: 1500000</span>
            </div>

            <div class="campo">
                <label>Plazo (días) <span class="req">*</span></label>
                <asp:TextBox ID="txtPlazo" runat="server" CssClass="input" TextMode="Number" min="1" max="3650" />
                <asp:RequiredFieldValidator ID="valPlazo" runat="server" ControlToValidate="txtPlazo"
                    ErrorMessage="Ingresa el plazo." CssClass="error-campo" Display="Dynamic" />
                <asp:RangeValidator ID="rngPlazo" runat="server" ControlToValidate="txtPlazo"
                    MinimumValue="1" MaximumValue="3650" Type="Integer"
                    ErrorMessage="Entre 1 y 3650 días." CssClass="error-campo" Display="Dynamic" />
            </div>

            <div class="campo">
                <label>Tasa anual (%) <span class="req">*</span></label>
                <asp:TextBox ID="txtTasa" runat="server" CssClass="input" TextMode="Number" min="0" max="100" step="0.001" />
                <asp:RequiredFieldValidator ID="valTasa" runat="server" ControlToValidate="txtTasa"
                    ErrorMessage="Ingresa la tasa." CssClass="error-campo" Display="Dynamic" />
            </div>

            <div class="campo">
                <label>Asesor <span class="req">*</span></label>
                <asp:TextBox ID="txtAsesor" runat="server" CssClass="input" placeholder="Nombre del ejecutivo" />
                <asp:RequiredFieldValidator ID="valAsesor" runat="server" ControlToValidate="txtAsesor"
                    ErrorMessage="Ingresa el asesor." CssClass="error-campo" Display="Dynamic" />
            </div>

            <div class="campo campo-full">
                <label>Observación</label>
                <asp:TextBox ID="txtObservacion" runat="server" CssClass="input" TextMode="MultiLine" Rows="3"
                    placeholder="Contexto de la solicitud (opcional)" />
            </div>

        </div>

        <div class="acciones-form">
            <a class="btn btn-ghost" href="Propuestas.aspx">Cancelar</a>
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar propuesta" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
        </div>
    </section>

</asp:Content>
