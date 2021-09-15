// add controller to app module
app.controller('appCtrlExportBillFileEvent', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlTaskForm', { $scope: $scope });

        // --------------------------------------------------------------------------------------------------------------------
        $scope.mvcController = "ExportBillFile";


        $scope.dgSetupEvents = {
            autoHeight: {
                isEnabled: true,
                minHeight: 295,
                offHeightAdj: 125,
                offHeightAdjSM: 125,
                offsetElements: ['#processtype_and_status']
            },
            selMode: "Row"
        };


        $scope.lineHeaderStatus = _service.loadResourceString("lbl_ExportBillFilesStatus");

        // ---------------------------------------------------------------------------------------------------------------------
        // Tab Click
        $scope.$on("exportbillfile:export_event", function (s, e) {
            $scope.$emit("mainform:currentform", $scope.formId);         // Change to Current Form
            $scope.getProcessLog();
        });


        // --------------------------------------------------------------------------------------------------------------------
        // Click Run
        $scope.onClickRun = function (s, e) {
            var content = 'msg_msg_Confirm_ExportBillFile' + '|' + $scope.event.processingMethod;
            $scope.requestAction($scope.eventExportBillFile, 'msg_title_ExportBillFile', content);
        };

        // --------------------------------------------------------------------------------------------------------------------
        $scope.prepareContinueRunTask = function () {
            // Set Process Type SELECT back to  last value
            if ($scope.running_task) {

                $scope.event.processingMethod = $scope.running_task.processing_method;

                //var key = null;
                //switch ($scope.running_task.task_name) {
                //    case "DDProcessExportFile":
                //        key = "IDX_PROCESSTYPE_EXPORTDDAFILE";
                //        break;
                //    case "DDProcessImportFile":
                //        key = "IDX_PROCESSTYPE_IMPORTDDAFILE";
                //        break;
                //}
                //if (key && $scope.lov_processtype) {
                //    var lst = $filter('filter')($scope.lov_processtype, { key: key }, true);
                //    if (lst.length > 0)
                //        $scope.event.processType = lst[0].value;
                //}
            }
        }


        // ---------------------------------------------------------------------------------------------------------------------
        // Export Bill File
        $scope.eventExportBillFile = "exportbillfile:exportfile";

        $scope.$on($scope.eventExportBillFile, function (s, e) {

            $scope.resetTps();  // Reset Tps

            $http({
                url: "ExportBillFile/ExportFile",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { data: $scope.event }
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

       

        // ----------------------------------------------------------------------------------------------------------------------
        // Action after Task Completion
        $scope.onTaskCompleted = function () {
            var form1 = $scope.findFormbyId('temp_storage');
            if (form1) {
                form1.refreshTable();         // Refresh Data
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Initial
        $scope.initLoad();
        $scope.initCheckRunningTask();                  // Check any task still running before by the same user
        $scope.getProcessLog();
        $scope.checkRecoveryExportFile();               // Only for Export File Module

       

    }]);
