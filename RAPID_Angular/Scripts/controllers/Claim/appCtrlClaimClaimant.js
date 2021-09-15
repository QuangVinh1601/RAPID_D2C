app.controller('appCtrlClaimClaimant', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });

        $scope.showButtons = true;

        // -------------------------------------------------------------------------------------------
        $scope.ClaimClaimant = {};

        $scope.SearchCln = {
            dialogs: null,
            cvClaimants: [],
            Selected: null
        };
        $scope.eventChangeClaimant = "claimclaimant:change";


        $scope.perm = $scope.partial_cln.perm;      // Permission


        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "claimclaimant:getdata";
        $scope.urlGetData = "ClaimClaimant/GetData";
        $scope.cvItemName = "ClaimClaimant";          // Refer to CollectionView key

        $scope.master_index_key = "ClaimId";
        $scope.index_key = "ClaimClaimantId";

        // -----------------------------------------------------------------------------------------------------
        // Service Request

        // Update
        $scope.urlUpdate = "ClaimClaimant/Update";

        // Cancel
        $scope.eventCancel = "claimclaimant:cancel";

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


        // -----------------------------------------------------------------------------------------------
        // Get Data 
        $scope.getData = function (params, option) {

            $scope.showList(false);

            // Clear existing data firstly
            $scope.ClaimClaimant = {};
            $scope.SearchCln.cvClaimants = [];

            $http({
                url: $scope.urlGetData,
                method: "POST",
                data: params,
                headers: $scope.tokenHeader
            })
           .then(function (response) {
               var data = _service.parseDateFormat(response.data);
               if (data.rec) {
                   if (data.rec.length > 0) {
                       // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                       $scope.ClaimClaimant = _service.decryptRecordFields(data.rec[0]);        // Only single record
                   }
               }
               if (data.lst_cln) {
                   $scope.SearchCln.cvClaimants = data.lst_cln;
               }
           })
            .finally(function () {
            });
        };

        // ----------------------------------------------------------------------------------------------
        $scope.onClickClaimantBtn = function () {
            $scope.showList(true);
        };

        // ----------------------------------------------------------------------------------------------
        $scope.showList = function (bShown)
        {
            if ($scope.SearchCln.dialogs) {
                var control = $scope.SearchCln.dialogs;
                if (bShown){
                    if (control.isVisible) {
                        control.hide();
                    } else {
                        control.show(false);
                    }
                }
                else {
                    control.hide();
                }
            }
        }


        // ----------------------------------------------------------------------------------------------
        // Double Click Claimant List
        $scope.onDblClickClaimantList = function () {

            $scope.showList(false);

            if ($scope.SearchCln.Selected) {
                if (!$scope.SearchCln.Selected.other) {
                    var content = "msg_msg_ChangeClaimant" + "|" + $scope.SearchCln.Selected.value;
                    $scope.$emit("messageBox:show",
                      {
                          clickAction1: $scope.eventChangeClaimant,
                          clickOption1: $scope.SearchCln.Selected,
                          convert: true,
                          icon: 'warning',
                          title: 'msg_title_ChangeClaimant',
                          content: content,
                          button1: 'btn_Yes',
                          button2: 'btn_No',
                          style_btn1: '',
                          style_btn2: ''
                      });
                }
            }
        };

        // ----------------------------------------------------------------------------------------------
        // Change Claimant 
        if ($scope.eventChangeClaimant !== null) {
            $scope.$on($scope.eventChangeClaimant, function (s, e) {
                $http({
                    url: "ClaimClaimant/GetContact",
                    method: "POST",
                    data: {contactId: e.contact_id},
                    headers: $scope.tokenHeader
                })
              .then(function (response) {
                  var data = _service.parseDateFormat(_service.decryptRecordFields(response.data));     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                  if (data) {
                      SelectedChangeValues(data);
                  }
              })
               .finally(function () {
               });

            });
        }

        function SelectedChangeValues(changed) {
            var keys = Object.keys(changed);
            var length = keys.length;
            for (var i = 0; i < length; i++) {
                var name = keys[i];
                $scope.ClaimClaimant[name] = changed[name];
            }
        }

        // --------------------------------------------------------------------------------------------------------
        // CONFIRM

        $scope.onClickConfirm = function () {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields($scope[$scope.cvItemName]),      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };

            // Save Data
            $http({
                method: 'POST',
                url: $scope.urlUpdate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };


        // ------------------------------------------------------------------------------------------------------
        // CallBack Action
        $scope.callback_Action = function (data) {
            if (!data.isOK) {
                if (data.isDetectChanged) {
                    //if (data.selected)
                    //    _service.updateMasterSelected($scope, $scope.parent, data.selected);
                    if (data.rec) {
                        var rec = _service.parseDateFormat(_service.decryptRecordFields(data.rec));     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        $scope.ClaimClaimant = rec;
                        $scope.editItem.oldVal = rec;
                        $scope.isEnabled = {
                            confirm: false,
                            cancel: true
                        };
                    }
                }
                _service.promptMessageBox(data);
            } else {
                var params = {};
                params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];
                $scope.getData(params);

                $rootScope.$broadcast('claim:clear_details_id', null);           // 1.9.2.0 (2018-4-26)

                if (data.selected)
                    _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(data.selected));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                _service.initStage($scope, $scope.parent);

                $scope.operMode = _enum.CRUD.Read;
            }
        };

    }]);


