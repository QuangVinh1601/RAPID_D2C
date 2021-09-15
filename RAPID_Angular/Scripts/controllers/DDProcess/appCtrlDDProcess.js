app.controller('appCtrlDDProcess', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlTaskForm', { $scope: $scope });

        // --------------------------------------------------------------------------------------------------------------------
        $scope.mvcController = "DDProcess";

        $scope.lineHeaderStatus = _service.loadResourceString("lbl_DDProcess_ImportExportStatus");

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
            var content = null;
            if ($scope.isProcessType($scope.event.processType, 'IDX_PROCESSTYPE_EXPORTDDAFILE')) {
                content = 'msg_msg_Confirm_ExportDDAFile' + '|' + $scope.event.processingMethod;
                $scope.requestAction($scope.eventExportDDAFile, 'msg_title_ExportDDAFile', content);
            } else if ($scope.isProcessType($scope.event.processType, 'IDX_PROCESSTYPE_IMPORTDDAFILE')) {
                if ($scope.files) {
                    if ($scope.files.length > 0) {
                        content = 'msg_msg_Confirm_ImportDDAFile' + '|' + $scope.event.processingMethod;
                        $scope.requestAction($scope.eventImportDDAFile, 'msg_title_ImportDDAFile', content);
                    }
                }
            } 
        };


        // --------------------------------------------------------------------------------------------------------------------
        $scope.prepareContinueRunTask = function () {
            // Set Process Type SELECT back to  last value
            if ($scope.running_task) {

                $scope.event.processingMethod = $scope.running_task.processing_method;

                var key = null;
                switch ($scope.running_task.task_name) {
                    case "DDProcessExportFile":
                        key = "IDX_PROCESSTYPE_EXPORTDDAFILE";
                        break;
                    case "DDProcessImportFile":
                        key = "IDX_PROCESSTYPE_IMPORTDDAFILE";
                        break;
                }
                if (key && $scope.lov_processtype) {
                    var lst = $filter('filter')($scope.lov_processtype, { key: key }, true);
                    if (lst.length > 0)
                        $scope.event.processType = lst[0].value;
                }
            }
        }

        // ---------------------------------------------------------------------------------------------------------------------
        // Export DDA File
        $scope.eventExportDDAFile = "dda:exportfile";

        $scope.$on($scope.eventExportDDAFile, function (s, e) {

            $scope.resetTps();  // Reset Tps

            $http({
                url: "DDProcess/ExportFile",
                method: "POST",
                headers: $scope.tokenHeader,
                data: {data: $scope.event}
            })
              .then(function (response) {
                  var data = response.data;
                  if (!data.isOK) {
                      _service.promptMessageBox(data);
                      $scope.getProcessLog();
                      $scope.onTaskCompleted();
                      if (data.tps) {
                          $scope.update_tps_fail(data.tps);
                      }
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
        });



        // ---------------------------------------------------------------------------------------------------------------------
        // Import DDA File
        $scope.eventImportDDAFile = "dda:importfile";
        $scope.processtype_importfile_key = "IDX_PROCESSTYPE_IMPORTDDAFILE";
        $scope.title_importfile_error = "msg_title_ImportDDAFile";
        $scope.urlImportFile = "DDProcess/ImportFile";

        $scope.$on($scope.eventImportDDAFile, function (s, e) {
            $scope.resetTps();  // Reset Tps
            $scope.doUploadFile();
        });


        // ----------------------------------------------------------------------------------------------------------------------
        // Initial
        $scope.initLoad();
        $scope.initCheckRunningTask();                  // Check any task still running before by the same user
        $scope.getProcessLog();
        $scope.checkRecoveryExportFile();               // Only for Export File Module

      

    }]);
