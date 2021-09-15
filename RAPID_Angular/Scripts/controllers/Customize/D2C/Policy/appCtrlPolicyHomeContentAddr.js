
app.controller('appCtrlPolicyHomeContentAddr', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });

        // -------------------------------------------------------------------------------------------
        $scope.hca = {};
        $scope.lst_hca = [];
        $scope.sel_hca = null;

        $scope.perm = $scope.partial_homecontentaddr.perm;      // Permission

        // -------------------------------------------------------------------------------------------------------
        // Get Data Event
        $scope.eventGetData = "policyhomecontentaddr:getdata";
        $scope.urlGetData = "PolicyHomeContentAddr/GetData";
        $scope.cvItemName = "hca";          // Refer to CollectionView key


        $scope.master_index_key = "PolicyId";

        // Cancel Event
        $scope.eventCancel = "policyhomecontentaddr:cancel";


        // Update Event
        //$scope.eventUpdate = "policyhomecontentaddr:saveupdate";
        $scope.urlUpdate = "PolicyHomeContentAddr/Update";


        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.getData = function (params, option) {

            // Clear existing data firstly
            $scope.hca = {};
            $scope.lst_hca = [];
            $scope.sel_hca = null;

            $http({
                url: $scope.urlGetData,
                method: "POST",
                data: params,
                headers: $scope.tokenHeader
            })
           .then(function (response) {
               var data = _service.parseDateFormat(response.data);
               if (data.hca) {
                   $scope.hca = data.hca;
               }
               if (data.lst_hca) {
                   $scope.lst_hca = data.lst_hca;
               }
           })
            .finally(function () {
            });
        };

        // -------------------------------------------------------------------------------------------------------
        // Value Changed
        $scope.onValueChanged = function (newVal, oldVal) {
           // Do Nothing
        };

        // -------------------------------------------------------------------------------------------------------
        // Change Home Content Address
        $scope.onChangeHomeContentAddr = function () {

            $scope.hca = $scope.sel_hca;


            $scope.isEnabled = {
                confirm: true,
                cancel: true
            };
            $scope.parent.$parent.lockScreen = true;                      // Lock
        };

        // --------------------------------------------------------------------------------------------------------
        // Cancel Action
        $scope.cancel = function (e) {
            var params = { policyId: $scope.Selected.PolicyId };
            $scope.getData(params);
            $scope.isEnabled = {
                confirm: false,
                cancel: false
            };
            $scope.parent.$parent.lockScreen = false;                      // Lock
        };

        // --------------------------------------------------------------------------------------------------------
        // Confirm Action
        $scope.onClickConfirm = function ()  {
            if ($scope.Selected && $scope.sel_hca) {

                $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

                $http({
                    method: 'POST',
                    url: $scope.urlUpdate,
                    headers: $scope.tokenHeader,
                    data: { rec1: $scope.Selected.PolicyId, rec2: $scope.sel_hca.id}
                }).then(function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                    $scope.callback_Action(response.data);
                }, function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                });
            }
            
        };

        // --------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


    }]);

