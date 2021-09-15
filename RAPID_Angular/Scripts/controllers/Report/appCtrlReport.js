
app.controller('appCtrlReport', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlTaskForm', { $scope: $scope });


        $scope.isGetProcessLog = false;                  // 1.9.9.0 (2018-8-7)   No Need 

        $scope.isRunning = false;
        $scope.resultFile = null;

        $scope.lov_outputformat = null;
        $scope.lov_report = [];
        $scope.lov_parameter = null;

        // Overwrite $scope.event
        $scope.event = {
            report: null,
            outputFormat: null,
            fileName: null
        };
        $scope.mvcController = "Report";

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Click Run
        $scope.onClickRun = function (s, e) {
            
            // 2.1.4.0 (2021-8-10)  Validate File Name
            if ($scope.validateReportFileName($scope.event.fileName, $scope.event.outputFormat)) {
                $scope.resultFile = null;

                var data = {
                    report: $scope.event.report,
                    parameter: $scope.lov_parameter,
                    format: $scope.event.outputFormat,
                    file_name: $scope.event.fileName
                };

                $http({
                    url: "Report/GenerateReport",
                    method: "POST",
                    headers: $scope.tokenHeader,
                    data: { data: data }
                })
                    .then(function (response) {
                        var data = response.data;
                        if (!data.isOK) {
                            _service.promptMessageBox(data);
                            $scope.getProcessLog();
                            $scope.onTaskCompleted();
                            $scope.isRunning = false;
                        }
                        // 2.1.4.0 (2021-7-14)
                        if (data.jwt) {
                            $scope.taskMonitor(null, data.jwt);
                            $scope.isRunning = true;
                        }
                        //if (data.guid) {
                        //    $scope.taskMonitor(data.guid);
                        //    $scope.isRunning = true;
                        //}
                    })
                    .finally(function (response) {
                    });
            } else {

                $scope.$emit("messageBox:show",
                {
                    convert: true,
                    icon: 'error',
                    title: 'msg_title_GenerateReport',
                    content: 'msg_msg_InvaildFileName',
                    button1: 'btn_OK',
                });

            }

        };

        // 2.1.4.0 (2021-8-9)
        $scope.validateReportFileName = function (filename, format) {

            var ret = false;

            if (filename && format) {
                if (typeof format.file_ext != 'undefined') {
                    ext_lst = [];
                    ext_lst.push(format.file_ext);
                    ret = _service.validateFileName(filename, ext_lst);
                }
            } 

            return ret;
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Prepare Hyperlink on the screen for download result file
        $scope.prepareExportFile = function () {
            if ($scope.tps.export) {
                if ($scope.tps.export.files) {
                    if ($scope.tps.export.files.length > 0) {
                        $scope.resultFile = $scope.tps.export.files[0];
                    }
                }
            }
        };

        // 2.1.0.0 (2020-9-8)   Change to Use DownloadFileByToken
        $scope.downloadReport = function () {
            if ($scope.resultFile) {
                var url = $scope.mvcController + '/DownloadFile_GetToken';
                $http({
                    method: 'POST',
                    url: url,
                    headers: $scope.tokenHeader,
                    data: $scope.resultFile
                })
                .then(function (response) {
                    var data = _service.parseDateFormat(response.data);
                    if (data.token) {
                        _service.downloadFileByToken($scope.url.appPath, $scope.mvcController, data.token);
                    } else {
                        _service.promptMessageBox(data);
                    }
                })
                 .finally(function () {
                 });
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Select Report
        $scope.onChangeReport = function () {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            $scope.lov_parameter = null;
            $scope.event.outputFormat = null;
            $scope.event.fileName = null;
            $scope.resultFile = null;
            $http({
                method: 'POST',
                url: "Report/GetParameters",
                headers: $scope.tokenHeader,
                data: {file_name : $scope.event.report.file_name}
            }).then(function (response) {

                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                var data = _service.parseDateFormat(response.data);
                if (data.lov_parameter) {
                    $scope.lov_parameter = data.lov_parameter;
                }
                    
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                }

            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Select Output File Format
        $scope.onChangeOutputFormat = function () {

            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)

            $scope.event.fileName = null;
            $scope.resultFile = null;

            // 2.0.5.0 (2019-3-6)
            if ($scope.event.outputFormat && $scope.event.report) {
                $http({
                    method: 'POST',
                    url: "Report/GetOutputFileName",
                    headers: $scope.tokenHeader,
                    data: {
                        file_name: $scope.event.report.file_name_full,              
                        file_ext: $scope.event.outputFormat.file_ext
                    }
                }).then(function (response) {

                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                    var data = _service.parseDateFormat(response.data);
                    if (data.fileName) {
                        $scope.event.fileName = data.fileName;
                    }
                   
                }, function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                });
            }
           
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        $scope.getParameterCount = function () {
            var count = null;
            if ($scope.lov_parameter) {
                count = $scope.lov_parameter.length;
            }
            return count;
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Load Report and File Format Listing
        $scope.isInitLoading = false;       // 1.9.3.0 (2018-5-29)
        $scope.initSetting = function () {

            // 1.9.4.0 (2018-5-31)
            if ($scope.perm.u) {
                $scope.isInitLoading = true;       // 1.9.3.0 (2018-5-29)

                $http({
                    method: 'POST',
                    url: "Report/GetSetting",
                    headers: $scope.tokenHeader,
                    data: null
                }).then(function (response) {
                    var data = _service.parseDateFormat(response.data);
                    if (data.lov_report)
                        $scope.lov_report = data.lov_report;
                    if (data.lov_outputformat)
                        $scope.lov_outputformat = data.lov_outputformat;
                    if (!data.isOK) {
                        _service.promptMessageBox(data);
                    }

                    $scope.isInitLoading = false;       // 1.9.3.0 (2018-5-29)
                    $scope.promptInitMsg();             // 1.9.3.0 (2018-5-30)   workaround
                }, function (response) {

                });
            } else {
                $scope.promptInitMsg();                 // 1.9.3.0 (2018-5-30)   workaround
            }

           

        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Init
        $scope.initLoad();
        $scope.initSetting();
    }]);