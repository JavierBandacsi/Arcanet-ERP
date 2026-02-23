<%--<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="despacho.Dashboard" %>--%>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Dashboard</title>
    
    <!-- Bootstrap CSS -->
    <link href="css/bootstrap.min.css" rel="stylesheet">
    
    <!-- Main CSS -->
    <link href="css/main.css" rel="stylesheet">
    
    <!-- Ion Icons -->
    <link href="fonts/icomoon/icomoon.css" rel="stylesheet">
    
    <!-- C3 CSS -->
    <link href="css/c3/c3.css" rel="stylesheet">
    
    <!-- NVD3 CSS -->
    <link href="css/nvd3/nv.d3.css" rel="stylesheet">
    
    <!-- Horizontal bar CSS -->
    <link href="css/horizontal-bar/chart.css" rel="stylesheet">
    
    <!-- Calendar Heatmap CSS -->
    <link href="css/heatmap/cal-heatmap.css" rel="stylesheet">
    
    <!-- Circliful CSS -->
    <link href="css/circliful/circliful.css" rel="stylesheet">
    
    <!-- OdoMeter CSS -->
    <link href="css/odometer.css" rel="stylesheet">
</head>
<body>
    		<!-- Dashboard Wrapper Start -->
		<div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
    <div class="container-fluid">
  

<!-- Top Bar Starts -->
<div class="top-bar clearfix">
    <div class="row gutter">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="d-flex align-items-center">
                <div class="page-title d-flex align-items-center">
                    <h3 class="me-3">Portfolio Dashboard</h3>
                    <a href="home.aspx" class="btn btn-primary">Regresar</a>
                </div>
            </div>
        </div>
    </div>
</div>
<!-- Top Bar Ends -->

        
        <div class="row gutter">
            <div class="col-lg-2 col-md-12 col-sm-12 col-xs-12">
                <div class="row gutter">
                    <div class="col-lg-12 col-md-6 col-sm-6 col-xs-6">
                        <div class="panel height1">
                            <div class="panel-heading">
                                <h4>Projects</h4>
                            </div>
                            <div class="panel-body">
                                <div class="sessions">
                                    <h2 class="text-primary">20</h2>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row gutter">
                    <div class="col-lg-12 col-md-6 col-sm-6 col-xs-6">
                        <div class="panel height1">
                            <div class="panel-heading">
                                <h4>Effort</h4>
                            </div>
                            <div class="panel-body">
                                <div class="sessions">
                                    <h2 class="text-primary">18K</h2>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row gutter">
                    <div class="col-lg-12 col-md-6 col-sm-6 col-xs-6">
                        <div class="panel height1">
                            <div class="panel-heading">
                                <h4>Effort Completed</h4>
                            </div>
                            <div class="panel-body">
                                <div class="sessions">
                                    <h2 class="text-primary">6,596</h2>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row gutter">
                    <div class="col-lg-12 col-md-6 col-sm-6 col-xs-6">
                        <div class="panel height1">
                            <div class="panel-heading">
                                <h4>Effort Remaining</h4>
                            </div>
                            <div class="panel-body">
                                <div class="sessions">
                                    <h2 class="text-primary">11K</h2>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="col-lg-10 col-md-12 col-sm-12 col-xs-12">
                <div class="row gutter">
                    <div class="col-lg-4 col-md-4 col-sm-4 col-xs-12">
                        <div class="panel height2">
                            <div class="panel-heading">
                                <h4>Projects by Progress</h4>
                            </div>
                            <div class="panel-body center-text">
                                <div id="donutChart" class="chart-height1"></div>    
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-4 col-md-4 col-sm-4 col-xs-12">
                        <div class="panel height2">
                            <div class="panel-heading">
                                <h4>Projects by Progress</h4>
                            </div>
                            <div class="panel-body center-text">
                                <div id="stackedBarGraph" class="chart-height1"></div>    
                            </div>
                        </div>
                    </div>

                    <div class="col-lg-4 col-md-4 col-sm-4 col-xs-12">
                        <div class="panel height2">
                            <div class="panel-heading">
                                <h4>Effort by Project</h4>
                            </div>
                            <div class="panel-body center-text">
                                <div id="pieChart" class="chart-height1"></div>    
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row gutter">
                    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                        <div class="panel height2">
                            <div class="panel-heading">
                                <h4>Projects by Project Manager</h4>
                            </div>
                            <div class="panel-body center-text">
                                <div id="maleVsFemale" class="chart-height1"></div>    
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
  

    <!-- Scripts -->
    <script src="js/jquery.js"></script>
    <script src="js/bootstrap.min.js"></script>
    <script src="js/sparkline/retina.js"></script>
    <script src="js/sparkline/custom-sparkline.js"></script>
    <script src="js/scrollup/jquery.scrollUp.js"></script>
    <script src="js/d3/d3.v3.min.js"></script>
    <script src="js/d3/d3.powergauge.js"></script>
    <script src="js/d3/gauge.js"></script>
    <script src="js/d3/gauge-custom.js"></script>
    <script src="./js/c3/c3.min.js"></script>
    <script src="./js/c3/c3.custom.js"></script>
    <script src="js/nvd3/nv.d3.js"></script>
    <script src="js/nvd3/nv.d3.custom.boxPlotChart.js"></script>
    <script src="js/nvd3/nv.d3.custom.stackedAreaChart.js"></script>
    <script src="js/horizontal-bar/horizBarChart.min.js"></script>
    <script src="js/horizontal-bar/horizBarCustom.js"></script>
    <script src="js/gaugemeter/gaugeMeter-2.0.0.min.js"></script>
    <script src="js/gaugemeter/gaugemeter.custom.js"></script>
    <script src="js/heatmap/cal-heatmap.min.js"></script>
    <script src="js/heatmap/cal-heatmap.custom.js"></script>
    <script src="js/odometer/odometer.min.js"></script>
    <script src="js/odometer/custom-odometer.js"></script>
    <script src="js/peity/peity.min.js"></script>
    <script src="js/peity/custom-peity.js"></script>
    <script src="js/circliful/circliful.min.js"></script>
    <script src="js/circliful/circliful.custom.js"></script>
    <script src="js/custom.js"></script>
</body>
</html>