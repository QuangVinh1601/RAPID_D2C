app.controller('appCtrlImportReconFile', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlTaskForm', { $scope: $scope });


        // --------------------------------------------------------------------------------------------------------------------
        // 1.9.7.0 (2018-7-25)
        if ($scope.event && $scope.syscfg) {
            if ($scope.syscfg.genericprocmethod) {
                $scope.event.processingMethod = $scope.syscfg.genericprocmethod;
            }
        }


        // --------------------------------------------------------------------------------------------------------------------
        $scope.mvcController = "ImportReconFile";

        $scope.lineHeaderStatus = _service.loadResourceString("lbl_ImportReconFilesStatus");

        $scope.dgSetupEvents = {
            autoHeight: {
                isEnabled: true,
                minHeight: 320,
                offHeightAdj: 100,
                offHeightAdjSM: 100,
                offsetElements: ['#processtype_and_status']
            },
            selMode: "Row"
        };

        // --------------------------------------------------------------------------------------------------------------------
        // Click Run
        $scope.onClickRun = function (s, e) {
            if ($scope.files) {
                if ($scope.files.length > 0) {
                    // 1.9.7.0 (2018-7-26)  Support Generic Processing Method
                    content = 'msg_msg_Confirm_ImportReconFile' + '|' + $scope.event.processingMethod;
                    if ($scope.syscfg.import_allprocmethod) {
                        content = 'msg_msg_Confirm_ImportReconFileGeneric';
                    }
                    $scope.requestAction($scope.eventImportReconFile, 'msg_title_ImportReconFile', content);
                }
            }
        };


        // --------------------------------------------------------------------------------------------------------------------
        $scope.prepareContinueRunTask = function () {
            // Set Process Type SELECT back to  last value
            if ($scope.running_task) {
                $scope.event.processingMethod = $scope.running_task.processing_method;
            }
        };

        // --------------------------------------------------------------------------------------------------------------------
        // Import Recon File
        $scope.eventImportReconFile = "importreconfile/importfile";

        $scope.processtype_importfile_key = "IDX_PROCESSTYPE_UPLOADRECON";
        $scope.title_importfile_error = "msg_title_ImportReconFile";
        $scope.urlImportFile = "ImportReconFile/ImportFile";

        $scope.$on($scope.eventImportReconFile, function (s, e) {
            $scope.resetTps();  // Reset Tps
            $scope.doUploadFile();
        });


        // ----------------------------------------------------------------------------------------------------------------------
        // 1.9.7.0 (2018-7-26)  Support Generic Processing Method
        // 2.1.4.0 (2021-7-24)  add token
        $scope.insertProcessLog = function (jwt) {
            $scope.proc_id = null;
            var processing_method = $scope.event.processingMethod;
            if ($scope.syscfg.import_allprocmethod) {
                processing_method = null;
            }

            var data = {
                proctype_arg: $scope.processtype_importfile_key,
                status_arg: "IDX_PROCESSSTATUS_INPROGRESS",
                proc_path: $scope.files[0].name,
                processing_method: processing_method
            };

            $http({
                method: 'POST',
                url: 'ImportReconFile/InsertProcessLog',            // 2.1.4.0 (2021-7-25)
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                if ($scope.callback_InsertProcessLog(response.data)) {
                    $scope.uploadFile(jwt);
                }
            }, function (response) {

            });
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Initial
        $scope.initLoad();
        $scope.initCheckRunningTask();                  // Check any task still running before by the same user
        $scope.getProcessLog();
        $scope.checkPromptInitMsg();                    // 1.9.3.0 (2018-5-30)  Workaround


    }]);