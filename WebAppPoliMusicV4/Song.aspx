<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    Datos obtenidos de llamada a servicio SOAP + XML
    <asp:GridView ID="gridViewSong" runat="server"></asp:GridView>
    <hr />
    <asp:GridView ID="gridViewSong1" runat="server" AutoGenerateColumns="False" DataKeyNames="ID_SONG"> 
        <Columns> 
            <asp:TemplateField HeaderText="Id"  HeaderStyle-HorizontalAlign="Left"> 
                <ItemTemplate> 
                    <asp:Label ID="lblId" runat="server" Text='<%# Bind("ID_SONG") %>'></asp:Label> 
                </ItemTemplate> 
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Song Name" HeaderStyle-HorizontalAlign="Left"> 
                <ItemTemplate> 
                    <asp:Label ID="lblName" runat="server" Text='<%# Bind("SONG_NAME") %>'></asp:Label> 
                </ItemTemplate> 
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Song File" HeaderStyle-HorizontalAlign="Left"> 
                <ItemTemplate> 
                    <audio id="mp3PlayerHtml5" runat="server" controls="controls" preload="none"
                        src='<%# Eval("AUDIO_URL") %>' visible='<%# !string.IsNullOrEmpty((string)Eval("AUDIO_URL")) %>'>
                        Tu navegador no admite la reproducción de audio.
                    </audio>
                    <asp:Label runat="server" Text="Archivo de audio no disponible."
                        Visible='<%# string.IsNullOrEmpty((string)Eval("AUDIO_URL")) %>' />
                </ItemTemplate> 
            </asp:TemplateField> 
        </Columns> 
        </asp:GridView> 
</asp:Content>

