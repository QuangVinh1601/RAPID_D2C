app.controller('appCtrlCorrespondence', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlCorrespondence', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        // --------------------------------------------------------------------------------------------------------------------
        $scope.mvcController = "Correspondence";

        $scope.isRunning = false;

        // Overwrite $scope.event
        $scope.event = {
            showAllTypes: false,
            correspondenceType: null,
            showZeroRecords: false
        };


        $scope.dgSetup = {
            height: "175px",
            selMode: "Row"
        };

        $scope.cvMain = [];
     
        // ----------------------------------------------------------------------------------------------------------------------------------
        //  Show Zero Records
        $scope.onClickShowZeroRecords = function () {
            if ($scope.cvMain) {
                if ($scope.cvMain.items) {
                    if (typeof $scope.cvMain.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                        $scope.cvMain.refresh();
                    if (typeof $scope.cvMain.moveCurrentToFirst !== "undefined")        // 1.9.3.0 (2018-5-30)
                        $scope.cvMain.moveCurrentToFirst();
                }
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        //  Show All Types
        $scope.onClickShowAllTypes = function () {
            $scope.getCorrspondenceProduct();
        };


        // ----------------------------------------------------------------------------------------------------------------------------------
        // Change Corresspondence Type
        $scope.onChangeCorrespondenceType = function () {
            $scope.getCorrspondenceProduct();
        };


        // ----------------------------------------------------------------------------------------------------------------------------------
        // Get Correspondence Product Listing

        $scope.loadingStatus = null;          // Loading Status


        $scope.getCorrspondenceProduct = function () {

            $scope.cvMain = [];

            if ($scope.event.showAllTypes || $scope.event.correspondenceType) {

                var url = $scope.mvcController + "/GetCorrespondenceProduct";

                // Loading Status
                $scope.loadingStatus = (!$scope.event.showAllTypes) ? _service.stringFormat(_service.loadResourceString("status_LoadingCorrespondenceType"), $scope.event.correspondenceType) :
                                                                      _service.loadResourceString("status_LoadingAllTypes");

                // Data
                var data = (!$scope.event.showAllTypes) ? { corr_type: $scope.event.correspondenceType } : null;


                $http({
                    method: 'POST',
                    url: url,
                    headers: $scope.tokenHeader,
                    data: data
                })
              .then(function (response) {
                  var data = _service.parseDateFormat(response.data);
                  $scope.cvMain = new wijmo.collections.CollectionView(data);
                  $scope.cvMain.filter = filterShowZeroRecords;
                  if (typeof $scope.cvMain.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                      $scope.cvMain.refresh();
                  if (typeof $scope.cvMain.moveCurrentToFirst !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvMain.moveCurrentToFirst();
                  
              })
               .finally(function () {
                   $scope.loadingStatus = null;
               });
            }

          

        };


        function filterShowZeroRecords(x) {
            if ($scope.event.showZeroRecords) {
                return true;
            } else {
                return x.RecordCount > 0;
            }
        };


        // ----------------------------------------------------------------------------------------------------------------------------------
        // Get Count Selected Print
        $scope.getCountSelectedPrint = function () {
            var count = 0;
            if ($scope.cvMain) {
                if ($scope.cvMain.items) {
                    var selected = $scope.cvMain.items.filter(function (x) {
                        return (x.Selected == true);
                    });
                    count = selected.length;
                }
            }
            return count;
        };

        // --------------------------------------------------------------------------------------------------------------------
        // Click Run
        $scope.onClickRun = function (s, e) {
            $scope.requestAction($scope.eventGenerateCorrespondence, 'msg_title_Correspondence', 'msg_msg_Confirm_GenerateCorrespondence');
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Generate Correspondence
        $scope.eventGenerateCorrespondence = "correspondence:generate";
        $scope.lst_generate = null;
        $scope.total_generate = null;
        $scope.curr_generate = null;
        $scope.$on($scope.eventGenerateCorrespondence, function (s, e) {

            $scope.lst_generate = null;
            $scope.total_generate = null;
            $scope.curr_generate = null;

            if ($scope.cvMain) {
                if ($scope.cvMain.items) {
                    var selected = $scope.cvMain.items.filter(function (x) {
                        return (x.Selected == true);
                    });
                    $scope.lst_generate = selected;
                    $scope.total_generate = selected.length;
                    $scope.curr_generate = 0;
                    $scope.doGenerate();
                }
            }
           
        });

        $scope.doGenerate = function () {
            if ($scope.lst_generate) {
                if ($scope.lst_generate.length > 0) {
                    var corr = $scope.lst_generate.shift();
                    $scope.curr_generate++;
                    $scope.loadingStatus = _service.stringFormat(_service.loadResourceString("status_GenerateCorrespondence"),
                                                $scope.curr_generate, $scope.total_generate, corr.CorrespondenceType, corr.ProductType);
                    $scope.resetTps();  // Reset Tps
                    $http({
                        url: "Correspondence/GenerateCorrespondence",
                        method: "POST",
                        headers: $scope.tokenHeader,
                        data: { data: corr }
                    })
                      .then(function (response) {
                          var data = response.data;
                          if (!data.isOK) {
                              _service.promptMessageBox(data);
                              $scope.doTaskCompleted();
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
                    $scope.doTaskCompleted();
                }
            } 
        }

        // ---------------------------------------------------------------------------------------------------------------------------------
        // 
        $scope.onTaskCompleted = function () {
            $scope.doGenerate();        // Generate Next Correspondence if exists
        };


        $scope.doTaskCompleted = function () {
            $scope.isRunning = false;
            $scope.loadingStatus = null;          // Loading Status
            $scope.getCorrspondenceProduct();
            $scope.getHistory();
        };


     
        // ----------------------------------------------------------------------------------------------------------------------------------
        // Horizontal Splitter Resize
        $("#CorrespondencePanelTop").resizable({
            handleSelector: ".splitter-horizontal",
            resizeWidth: false,
            onDrag: function (e, $el, newWidth, newHeight, opt) {

                // Make sure newHeight is set between the range 250-500px

                //console.log(newHeight);

                if (newHeight < 250.0)
                    newHeight = 250.0;
                else if (newHeight > 500.0)
                    newHeight = 500.0;

                $el.height(newHeight);


                // Datagrid Resize (height)
                $scope.dgSetup.height = newHeight - 75.0;


                // Refresh Data Grid
                if ($scope.cvMain) {
                    if (typeof $scope.cvMain.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                        $scope.cvMain.refresh();
                }


               
                // explicitly return **false** if you don't want 
                // auto-height computation to occur
                return false;

            }
        });


        // ----------------------------------------------------------------------------------------------------------------------------------
        // Init
        $scope.initLoad();
        $scope.getHistory();

    }]);