<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Default.aspx.vb" Inherits="ProgrammingTest_VB.NET._Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dev Interview Programming Test - VB.NET</title>

    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f3f6f9;
            color: #333;
            margin: 0;
            padding: 0;
        }

        form {
            width: 90%;
            max-width: 600px;
            margin: 40px auto;
            background: #fff;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
        }

        section {
            margin-bottom: 30px;
        }

        h2 {
            color: #1976d2;
            font-size: 1.4rem;
            border-bottom: 2px solid #1976d2;
            display: inline-block;
            margin-bottom: 15px;
        }

        input[type="text"], input[type="number"], .aspNetDisabled {
            width: 100%;
            padding: 10px;
            margin-bottom: 10px;
            border: 1px solid #ccc;
            border-radius: 4px;
            font-size: 1rem;
            transition: border-color 0.3s;
        }

        input[type="text"]:focus {
            border-color: #1976d2;
            outline: none;
        }

        input[type="submit"], button, .aspNetButton {
            background-color: #1976d2;
            color: #fff;
            border: none;
            padding: 10px 15px;
            font-size: 1rem;
            border-radius: 4px;
            cursor: pointer;
            transition: background-color 0.3s;
        }

        input[type="submit"]:hover, button:hover {
            background-color: #1565c0;
        }

        p {
            margin-top: 10px;
        }

        .result {
            font-weight: bold;
            color: #2e7d32;
        }

        #lblSpiral {
            display: block;
            margin-top: 10px;
            font-family: "Courier New", monospace;
            background: #f9f9f9;
            padding: 10px;
            border-radius: 4px;
            border: 1px solid #ddd;
            white-space: pre-wrap;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div>
            <section class="col-md-4" aria-labelledby="exercise1">
                <h2 id="exercise1">Exercise 1</h2>
                <asp:TextBox ID="txtAmount" runat="server" placeholder="Enter an amount"></asp:TextBox>
                <asp:Button ID="btnConvert" runat="server" Text="Convert" OnClick="btnConvert_Click"/>
                <p>Result: <asp:Label ID="lblResult" runat="server" CssClass="result"></asp:Label></p>
            </section>

            <section class="col-md-4" aria-labelledby="exercise3">
                <h2 id="exercise3">Exercise 3</h2>
                <asp:TextBox ID="txtNumber" runat="server" placeholder="Enter an integer"></asp:TextBox>
                <asp:Button ID="btnGenerate" runat="server" Text="Generate Spiral" OnClick="btnGenerate_Click" />
                <asp:Label ID="lblSpiral" runat="server" Text="" />
            </section>
        </div>
    </form>
</body>
</html>
