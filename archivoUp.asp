<%@LANGUAGE="VBSCRIPT" CODEPAGE="65001"%>
<!--#include file="Connections/conecta1.asp" -->
<!--#include file="config.asp"-->
<!doctype html>
<html>
<head>
<meta http-equiv="X-UA-Compatible" content="IE=edge">
<meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no">
<link href="Plantilla/bootstrap/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<link href="Plantilla/assets/css/plugins.css" rel="stylesheet" type="text/css" />
<link href="Plantilla/assets/css/structure.css" rel="stylesheet" type="text/css" class="structure" />
<link href="Plantilla/assets/css/tables/table-basic.css" rel="stylesheet" type="text/css" />
<meta charset="utf-8">
<title>Arcanet-Compras</title>
</head>

<body>
<p><table width="93%" border="1" align="center" cellpadding="0" cellspacing="0" class="table table-bordered" >
        <tr bgcolor="#acb0c3" class="text-center">
          <td colspan="4" style="color: white">Archivos</td>
        </tr>
        <tr class="text-center">
          <td><strong>Nombre Archivo</strong></td>
          <td><strong>Descripcion</strong></td>
          <td><strong>Descargar Archivos</strong></td>
          <td><strong>Eliminar Archivo</strong></td>
        </tr>
        <%If Trim(Request.QueryString("pagina")) = "solicitud" Then 
'-------------------------------Solicitud-------------------------------------------------'		
			Set Recordset3_cmd = Server.CreateObject ("ADODB.Command")
			Recordset3_cmd.ActiveConnection = MM_conecta1_STRING
			Recordset3_cmd.CommandText = "SELECT * FROM ksroc.archivos WHERE tipoAr = 'solicitud' AND NumeroAr = "&Trim(Request.QueryString("nr")) 
			Recordset3_cmd.Prepared = true
			Set Recordset3 = Recordset3_cmd.Execute
			While (NOT Recordset3.EOF) %>

        <tr>
          <td align="left" ><%=(Recordset3.Fields.Item("Ubicacionar").Value)%></td>
          <td align="left" ><%=(Recordset3.Fields.Item("Descripcionar").Value)%></td>
          <td align="center" ><a href="download.asp?file=D:/Plesk/Vhosts/arcanet.mx/httpdocs/Arcanet-Compras/archivos/<%=Recordset3.Fields.Item("Ubicacionar").Value%>" target="_blank" ><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg></a></td>
          <td align="center" ><a href="Cotmod.asp?nr=<%=request.QueryString("nr")%>&archivo=<%=Recordset3.Fields.Item("Ubicacionar").Value%>&tipo=requi&pagina=<%=Trim(Request.QueryString("pagina"))%>&estatus=<%=Trim(Request.QueryString("status"))%>&id=<%=Recordset3.Fields.Item("id_ar").Value%>"><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"></path><line x1="9" y1="14" x2="15" y2="14"></line></svg></a></td>
        </tr>
            
        <%
			  Recordset3.MoveNext()
           Wend
'------------------Requi--------------------------------------------------------------------------------'
		  ElseIf Trim(Request.QueryString("pagina")) = "req" Then
			Set Recordset3_cmd = Server.CreateObject ("ADODB.Command")
			Recordset3_cmd.ActiveConnection = MM_conecta1_STRING
			Recordset3_cmd.CommandText = "SELECT idsol FROM ksroc.requisicion WHERE idre = "&Trim(Request.QueryString("nr"))
			Recordset3_cmd.Prepared = true
			Set Recordset3 = Recordset3_cmd.Execute
			
			If Not IsNull(Recordset3.Fields.Item("idsol").Value) Then
				Set Recordset2_cmd = Server.CreateObject ("ADODB.Command")
				Recordset2_cmd.ActiveConnection = MM_conecta1_STRING
				Recordset2_cmd.CommandText = "SELECT * FROM ksroc.archivos WHERE tipoAr = 'solicitud' AND NumeroAr = "&Recordset3.Fields.Item("idsol").Value
				Recordset2_cmd.Prepared = true
				Set Recordset2 = Recordset2_cmd.Execute
				
				Recordset3.MoveFirst()
				
				While (Not Recordset2.EOF)%>
        <tr>
          <td align="left" ><%=(Recordset2.Fields.Item("Ubicacionar").Value)%></td>
          <td align="left" ><%=(Recordset2.Fields.Item("Descripcionar").Value)%></td>
          <td align="center" ><a href="download.asp?file=D:/Plesk/Vhosts/arcanet.mx/httpdocs/Arcanet-Compras/archivos/<%=Recordset2.Fields.Item("Ubicacionar").Value%>" target="_blank" ><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg></a></td>
          <td align="center" ><a href="Cotmod.asp?nr=<%=request.QueryString("nr")%>&archivo=<%=Recordset2.Fields.Item("Ubicacionar").Value%>&tipo=solicitud&pagina=<%=Trim(Request.QueryString("pagina"))%>&estatus=<%=Trim(Request.QueryString("status"))%>&id=<%=Recordset2.Fields.Item("id_ar").Value%>"><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"></path><line x1="9" y1="14" x2="15" y2="14"></line></svg></a></td>
        </tr>
			<%		Recordset2.MoveNext()
				Wend
			
				Set Recordset1_cmd = Server.CreateObject ("ADODB.Command")
				Recordset1_cmd.ActiveConnection = MM_conecta1_STRING
				Recordset1_cmd.CommandText = "SELECT * FROM ksroc.archivos WHERE tipoAr = 'req' AND NumeroAr = "&Trim(Request.QueryString("nr"))
				Recordset1_cmd.Prepared = true
				Set Recordset1 = Recordset1_cmd.Execute
				
				If Not Recordset1.EOF Then
				While (Not Recordset1.EOF)%>
        <tr>
          <td align="left" ><%=(Recordset1.Fields.Item("Ubicacionar").Value)%></td>
          <td align="left" ><%=(Recordset1.Fields.Item("Descripcionar").Value)%></td>
          <td align="center" ><a href="download.asp?file=D:/Plesk/Vhosts/arcanet.mx/httpdocs/Arcanet-Compras/archivos/<%=Recordset1.Fields.Item("Ubicacionar").Value%>" target="_blank" ><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg></a></td>
          <td align="center" ><a href="Cotmod.asp?nr=<%=request.QueryString("nr")%>&archivo=<%=Recordset1.Fields.Item("Ubicacionar").Value%>&tipo=solicitud&pagina=<%=Trim(Request.QueryString("pagina"))%>&estatus=<%=Trim(Request.QueryString("status"))%>&id=<%=Recordset1.Fields.Item("id_ar").Value%>"><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"></path><line x1="9" y1="14" x2="15" y2="14"></line></svg></a></td>
        </tr>
			<%		Recordset1.MoveNext()
				Wend
				End If
			Else
				Set Recordset3_cmd = Server.CreateObject ("ADODB.Command")
				Recordset3_cmd.ActiveConnection = MM_conecta1_STRING
				Recordset3_cmd.CommandText = "SELECT * FROM ksroc.archivos WHERE tipoAr = 'req' AND NumeroAr = "&Trim(Request.QueryString("nr"))
				Recordset3_cmd.Prepared = true
				Set Recordset3 = Recordset3_cmd.Execute
			
				While (Not Recordset3.EOF)%>
        <tr>
          <td align="left" ><%=(Recordset3.Fields.Item("Ubicacionar").Value)%></td>
          <td align="left" ><%=(Recordset3.Fields.Item("Descripcionar").Value)%></td>
          <td align="center" ><a href="download.asp?file=D:/Plesk/Vhosts/arcanet.mx/httpdocs/Arcanet-Compras/archivos/<%=Recordset3.Fields.Item("Ubicacionar").Value%>" target="_blank" ><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg></a></td>
          <td align="center" ><a href="Cotmod.asp?nr=<%=request.QueryString("nr")%>&archivo=<%=Recordset3.Fields.Item("Ubicacionar").Value%>&tipo=solicitud&pagina=<%=Trim(Request.QueryString("pagina"))%>&estatus=<%=Trim(Request.QueryString("status"))%>&id=<%=Recordset3.Fields.Item("id_ar").Value%>"><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"></path><line x1="9" y1="14" x2="15" y2="14"></line></svg></a></td>
        </tr>				
			<%		Recordset3.MoveNext()
				Wend
		  	End If
'---------------------Compras----------------------------------------------------------------------'		
		  ElseIf Trim(Request.QueryString("pagina")) = "compras" OR Trim(Request.QueryString("pagina")) = "comprasV" Then
			Set Recordset3_cmd = Server.CreateObject ("ADODB.Command")
			Recordset3_cmd.ActiveConnection = MM_conecta1_STRING
			Recordset3_cmd.CommandText = "SELECT idreq FROM ksroc.ocompra WHERE idoc = "&Trim(Request.QueryString("nr"))
			Recordset3_cmd.Prepared = true
			Set Recordset3 = Recordset3_cmd.Execute

			If Not Recordset3.EOF And (Recordset3.Fields.Item("idreq").Value) <> "0" Then
				Set Recordset2_cmd = Server.CreateObject ("ADODB.Command")
				Recordset2_cmd.ActiveConnection = MM_conecta1_STRING
				Recordset2_cmd.CommandText = "SELECT idsol FROM ksroc.requisicion WHERE idre = "&Recordset3.Fields.Item("idreq").Value
				Recordset2_cmd.Prepared = true
				Set Recordset2 = Recordset2_cmd.Execute
				
				If Not Recordset2.EOF And Not IsNull(Recordset2.Fields.Item("idsol").Value) Then
					Set Recordset1_cmd = Server.CreateObject ("ADODB.Command")
					Recordset1_cmd.ActiveConnection = MM_conecta1_STRING
					Recordset1_cmd.CommandText = "SELECT * FROM ksroc.archivos WHERE tipoAr = 'solicitud' AND NumeroAr = "&Recordset2.Fields.Item("idsol").Value
					Recordset1_cmd.Prepared = true
					Set Recordset1 = Recordset1_cmd.Execute
					
					Recordset2.MoveFirst()
					While Not (Recordset1.EOF)%>
          <td align="left" ><%=(Recordset1.Fields.Item("Ubicacionar").Value)%></td>
          <td align="left" ><%=(Recordset1.Fields.Item("Descripcionar").Value)%></td>
          <td align="center" ><a href="download.asp?file=D:/Plesk/Vhosts/arcanet.mx/httpdocs/Arcanet-Compras/archivos/<%=Recordset1.Fields.Item("Ubicacionar").Value%>" target="_blank" ><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg></a></td>
          <td align="center" ><a href="Cotmod.asp?nr=<%=request.QueryString("nr")%>&archivo=<%=Recordset1.Fields.Item("Ubicacionar").Value%>&tipo=solicitud&pagina=<%=Trim(Request.QueryString("pagina"))%>&estatus=<%=Trim(Request.QueryString("status"))%>&id=<%=Recordset1.Fields.Item("id_ar").Value%>"><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"></path><line x1="9" y1="14" x2="15" y2="14"></line></svg></a></td>
        </tr>
			<%		Recordset1.MoveNext()
				Wend
				
				Set Recordset1_cmd = Server.CreateObject ("ADODB.Command")
				Recordset1_cmd.ActiveConnection = MM_conecta1_STRING
				Recordset1_cmd.CommandText = "SELECT * FROM ksroc.archivos WHERE tipoAr = 'req' AND NumeroAr = "&Recordset3.Fields.Item("idreq").Value
				Recordset1_cmd.Prepared = true
				Set Recordset1 = Recordset1_cmd.Execute

				While(Not Recordset1.EOF)%>
          <td align="left" ><%=(Recordset1.Fields.Item("Ubicacionar").Value)%></td>
          <td align="left" ><%=(Recordset1.Fields.Item("Descripcionar").Value)%></td>
          <td align="center" ><a href="download.asp?file=D:/Plesk/Vhosts/arcanet.mx/httpdocs/Arcanet-Compras/archivos/<%=Recordset1.Fields.Item("Ubicacionar").Value%>" target="_blank" ><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg></a></td>
          <td align="center" ><a href="Cotmod.asp?nr=<%=request.QueryString("nr")%>&archivo=<%=Recordset1.Fields.Item("Ubicacionar").Value%>&tipo=solicitud&pagina=<%=Trim(Request.QueryString("pagina"))%>&estatus=<%=Trim(Request.QueryString("status"))%>&id=<%=Recordset1.Fields.Item("id_ar").Value%>"><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"></path><line x1="9" y1="14" x2="15" y2="14"></line></svg></a></td>
        </tr>
			<%		Recordset1.MoveNext()
				Wend
				Set Recordset1_cmd = Server.CreateObject ("ADODB.Command")
				Recordset1_cmd.ActiveConnection = MM_conecta1_STRING
				Recordset1_cmd.CommandText = "SELECT * FROM ksroc.archivos WHERE tipoAr = 'compras' AND NumeroAr = "&Trim(Request.QueryString("nr"))
				Recordset1_cmd.Prepared = true
				Set Recordset1 = Recordset1_cmd.Execute
				
				While(Not Recordset1.EOF)%>

          <td align="left" ><%=(Recordset1.Fields.Item("Ubicacionar").Value)%></td>
          <td align="left" ><%=(Recordset1.Fields.Item("Descripcionar").Value)%></td>
          <td align="center" ><a href="download.asp?file=D:/Plesk/Vhosts/arcanet.mx/httpdocs/Arcanet-Compras/archivos/<%=Recordset1.Fields.Item("Ubicacionar").Value%>" target="_blank" ><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg></a></td>
          <td align="center" ><a href="Cotmod.asp?nr=<%=request.QueryString("nr")%>&archivo=<%=Recordset1.Fields.Item("Ubicacionar").Value%>&tipo=solicitud&pagina=<%=Trim(Request.QueryString("pagina"))%>&estatus=<%=Trim(Request.QueryString("status"))%>&id=<%=Recordset1.Fields.Item("id_ar").Value%>"><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"></path><line x1="9" y1="14" x2="15" y2="14"></line></svg></a></td>
        </tr>
			<%		Recordset1.MoveNext()
				Wend
				
				Else
					Set Recordset2_cmd = Server.CreateObject ("ADODB.Command")
					Recordset2_cmd.ActiveConnection = MM_conecta1_STRING
					Recordset2_cmd.CommandText = "SELECT * FROM ksroc.archivos WHERE tipoAr = 'req' AND NumeroAr = "&Recordset3.Fields.Item("idreq").Value
					Recordset2_cmd.Prepared = true
					Set Recordset2 = Recordset2_cmd.Execute
				
					While(Not Recordset2.EOF)%>
          <td align="left" ><%=(Recordset2.Fields.Item("Ubicacionar").Value)%></td>
          <td align="left" ><%=(Recordset2.Fields.Item("Descripcionar").Value)%></td>
          <td align="center" ><a href="download.asp?file=D:/Plesk/Vhosts/arcanet.mx/httpdocs/Arcanet-Compras/archivos/<%=Recordset2.Fields.Item("Ubicacionar").Value%>" target="_blank" ><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg></a></td>
          <td align="center" ><a href="Cotmod.asp?nr=<%=request.QueryString("nr")%>&archivo=<%=Recordset2.Fields.Item("Ubicacionar").Value%>&tipo=solicitud&pagina=<%=Trim(Request.QueryString("pagina"))%>&estatus=<%=Trim(Request.QueryString("status"))%>&id=<%=Recordset2.Fields.Item("id_ar").Value%>"><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"></path><line x1="9" y1="14" x2="15" y2="14"></line></svg></a></td>
        </tr>
			<%		Recordset2.MoveNext()
				Wend
					Set Recordset2_cmd = Server.CreateObject ("ADODB.Command")
					Recordset2_cmd.ActiveConnection = MM_conecta1_STRING
					Recordset2_cmd.CommandText = "SELECT * FROM ksroc.archivos WHERE tipoAr = 'compras' AND NumeroAr = "&Trim(Request.QueryString("nr"))
					'response.write Recordset2_cmd.CommandText'
					Recordset2_cmd.Prepared = true
					Set Recordset2 = Recordset2_cmd.Execute
				
					While(Not Recordset2.EOF)%>
          <td align="left" ><%=(Recordset2.Fields.Item("Ubicacionar").Value)%></td>
          <td align="left" ><%=(Recordset2.Fields.Item("Descripcionar").Value)%></td>
          <td align="center" ><a href="download.asp?file=D:/Plesk/Vhosts/arcanet.mx/httpdocs/Arcanet-Compras/archivos/<%=Recordset2.Fields.Item("Ubicacionar").Value%>" target="_blank" ><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg></a></td>
          <td align="center" ><a href="Cotmod.asp?nr=<%=request.QueryString("nr")%>&archivo=<%=Recordset2.Fields.Item("Ubicacionar").Value%>&tipo=solicitud&pagina=<%=Trim(Request.QueryString("pagina"))%>&estatus=<%=Trim(Request.QueryString("status"))%>&id=<%=Recordset2.Fields.Item("id_ar").Value%>"><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"></path><line x1="9" y1="14" x2="15" y2="14"></line></svg></a></td>
        </tr>
			<%		Recordset2.MoveNext()
				Wend
				End If
			Else
				Set Recordset2_cmd = Server.CreateObject ("ADODB.Command")
				Recordset2_cmd.ActiveConnection = MM_conecta1_STRING
				Recordset2_cmd.CommandText = "SELECT * FROM ksroc.archivos WHERE tipoAr = 'compras' AND NumeroAr = "&Trim(Request.QueryString("nr"))
				Recordset2_cmd.Prepared = true
				Set Recordset2 = Recordset2_cmd.Execute
				
				While(Not Recordset2.EOF)%>
          <td align="left" ><%=(Recordset2.Fields.Item("Ubicacionar").Value)%></td>
          <td align="left" ><%=(Recordset2.Fields.Item("Descripcionar").Value)%></td>
          <td align="center" ><a href="download.asp?file=D:/Plesk/Vhosts/arcanet.mx/httpdocs/Arcanet-Compras/archivos/<%=Recordset2.Fields.Item("Ubicacionar").Value%>" target="_blank" ><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg></a></td>
          <td align="center" ><a href="Cotmod.asp?nr=<%=request.QueryString("nr")%>&archivo=<%=Recordset2.Fields.Item("Ubicacionar").Value%>&tipo=solicitud&pagina=<%=Trim(Request.QueryString("pagina"))%>&estatus=<%=Trim(Request.QueryString("status"))%>&id=<%=Recordset2.Fields.Item("id_ar").Value%>"><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z"></path><line x1="9" y1="14" x2="15" y2="14"></line></svg></a></td>
        </tr>
			<%		Recordset2.MoveNext()
				Wend                
			End If
		  End If'paginas'%>
          <tr>
              <td >&nbsp;</td>
              <td >&nbsp;</td>
              <td >&nbsp;</td>
              <td ><a href="subirCot.asp?tipo=solicitud&amp;nr=<%=Request.QueryString("nr")%>&pagina=<%=Trim(Request.QueryString("pagina"))%>&estatus=<%=Trim(Request.QueryString("estatus"))%>" target="_top"><svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path><polyline points="17 8 12 3 7 8"></polyline><line x1="12" y1="3" x2="12" y2="15"></line></svg>Subir Archivos</a></td>
         </tr>
      </table></p>
    <script src="Plantilla/assets/js/libs/jquery-3.1.1.min.js"></script>
    <script src="Plantilla/bootstrap/js/popper.min.js"></script>
    <script src="Plantilla/bootstrap/js/bootstrap.min.js"></script>
    <script src="Plantilla/plugins/perfect-scrollbar/perfect-scrollbar.min.js"></script>
    <script src="Plantilla/plugins/table/datatable/datatables.js"></script>
</body>
</html>
