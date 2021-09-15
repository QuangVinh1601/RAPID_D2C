'use strict';

app.controller('appCtrlProductCampaign', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });


        // 1.9.7.0 (2018-7-26)    Support Campaign Questionnaire


        $scope.cvCampaign = [];

        $scope.dgSetup = {
            height: ($scope.syscfg.campaign_ques) ? "150px"  : "275px",
            selMode: "Row"
        };

        $scope.operMode = _enum.CRUD.Read;

        $scope.dgCtrlName = "dgCampaign";              //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_campaign";         //  Refer to Edit Form Name

        $scope.parent = $scope.$parent.$parent.$parent;  // navCtrl

        $scope.mvcController = "ProductCampaign";
        $scope.master_index_key = "ProductId";
        $scope.index_key = "CampaignId";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // Context Menu
        $scope.cxtMnu = $scope.partial_campaign.cxtMnu;       //  Context Menu

        // --------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "productcampaign:getdata";
        $scope.urlGetData = "ProductCampaign/GetData";
        $scope.cvItemsName = "cvCampaign";

        // Add New 
        $scope.eventRequestAddNew = "productcampaign:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_CampaignCode";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";
        $scope.urlValidateAddNew = "ProductCampaign/ValidateAddNew";
        $scope.urlAddNew = "ProductCampaign/AddNew";

        // Update
        $scope.urlValidateUpdate = "ProductCampaign/ValidateUpdate";
        $scope.urlUpdate = "ProductCampaign/Update";

        // Delete 
        $scope.eventRequestDelete = "productcampaign:request_delete";
        $scope.titleDelete = "msg_title_Delete_CampaignCode";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.urlDelete = "ProductCampaign/Delete";

        // Copy
        $scope.eventRequestCopy = "productcampaign:request_copy";
        $scope.eventCopyDone = "productcampaign:copy:done";
        $scope.titleCopy = "msg_title_Copy_CampaignCode_WithCode";
        $scope.msgCopy = "msg_msg_Request_CopyRecord";

        $scope.urlCopy = "ProductCampaign/Copy";

        $scope.isCopyMode = false;

        // ----------------------------------------------------------------------------------------------------------------------
        // CallBack GetData 
        $scope.callback_GetData = function (response, option, option2) {

            // Fetch Data to related CollectionView
            var data = _service.parseDateFormat(response.data);
            _service.decryptFields(data);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            $scope.cvCampaign = new wijmo.collections.CollectionView(data);

            // Highlight back to previous item in the datagrid.
            if (option != undefined) {
                _service.selectGridRecordByIdx($scope.dgCampaign, $scope.cvCampaign, option);
            }

            // Get Data after Copy Mode => prompt edit form and enter update mode
            if (option != undefined && option2 === "copy") {
                var index = _service.findGridRecordIndex($scope.cvCampaign.items, option.field, option.id);
                if (index > -1) {
                    $scope.isCopyMode = true;
                    $scope.onClickUpdate(index);
                }
            }

        };


        // ----------------------------------------------------------------------------------------------------------------------
        // DataGrid Selection Changed
        $scope.selCampaign = null;
        $scope.selCampaignCode = null;
        $scope.dgSelectionChanged = function (s, e) {

            if ($scope.syscfg.campaign_ques) {
                if (e) {
                    var row = e._rng._row;
                    if (row > -1) {
                        $scope.selCampaign = $scope.cvCampaign.items[row];
                        if ($scope.selCampaign) {
                            $scope.selCampaignCode = " (" + $scope.selCampaign.CampaignCode + ")";
                            var params = { campaignId: $scope.selCampaign.CampaignId };
                            $scope.$broadcast("productquestions:getdata", params);
                        } else {
                            $scope.selCampaignCode = null;
                        }

                    }
                }

            }


        }


        // ----------------------------------------------------------------------------------------------------------------------
        // Context Menu
        $scope.onClickContextMenu = function (s, e) {
            var action = s.selectedItem.action;
            var row = s.selectedItem.row;
            switch (action) {
                case "addnew":
                    $scope.onClickAddNew();
                    break;
                case "copy":
                    $scope.onClickCopy(row);
                    break;
                case "edit":
                    $scope.onClickUpdate(row);
                    break;
                case "delete":
                    $scope.onClickDelete(row);
                    break;
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Copy
        $scope.onClickCopy = function (row) {
            if (row > -1) {
                var rec = $scope.cvCampaign.items[row];
                var title = $scope.titleCopy + "|" + rec.CampaignCode;

                $scope.$emit("messageBox:show",
                {
                      clickAction1: $scope.eventRequestCopy,
                      clickOption1: row,
                      convert: true,
                      icon: 'warning',
                      title: title,
                      content: $scope.msgCopy,
                      button1: 'btn_Yes',
                      button2: 'btn_No',
                      style_btn1: '',
                      style_btn2: ''
                });

            }
           
        };

        // Request Copy
        $scope.$on($scope.eventRequestCopy, function (s, e) {
            if (e > -1) {
                var rec = $scope.cvCampaign.items[e];
                if (rec) {

                    $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

                    $scope.operMode = _enum.CRUD.Create;
                    var copy = { campaign_id: rec.CampaignId, product_id: rec.ProductId };  // refer to CopyCampaignModel
                    var data = {
                        rec1: _service.encryptRecordFields(copy),               // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        rec2: null
                    };
                    $http({
                        method: 'POST',
                        url: $scope.urlCopy,
                        headers: $scope.tokenHeader,
                        data: data
                    }).then(function (response) {
                        $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                        var data = response.data;
                        if (data.isOK) {
                            data.clickAction1 = $scope.eventCopyDone;
                            data.clickOption1 = data.data;
                        }
                        _service.promptMessageBox(data);
                    }, function (response) {
                        $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                        $scope.operMode = _enum.CRUD.Read;
                    });
                }
            }
        });

        // Copy Completed
        $scope.$on($scope.eventCopyDone, function (s, e) {
            if (e) {
                var params = { productId: $scope.Selected.ProductId };

                var option = null;
                if (e.new_campaign)
                    option = { id: e.new_campaign.CampaignId, field: $scope.index_key };

                $scope.getData(params, option, "copy");     // option2 = "copy";

                if (e.selected)
                    _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(e.selected));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                _service.initStage($scope, $scope.parent);

                //    $scope.operMode = _enum.CRUD.Read;

                // End of Process
                $scope.isRunning = false;
            }
        });


        // ----------------------------------------------------------------------------------------------------------------------
        // Add New
        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew, $scope.urlAddNew);
        }

        // ----------------------------------------------------------------------------------------------------------------------
        // Update
        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.urlUpdate);
        }

        // ----------------------------------------------------------------------------------------------------------------------
        // Delete
        $scope.requestDelete = function (e) {
            if (e > -1) {
                $scope.operMode = _enum.CRUD.Delete;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[e];                 // Push Selected Item onto EditForm
                Save($scope.urlDelete);
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Common Private fuction

        // Validate
        function Validate(urlValidate, urlSave) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };

            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: data           // 
            }).then(function (response) {

                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    Save(urlSave);
                }
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }

        // Save
        function Save(urlSave) {

            $scope.isCopyMode = false;

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };

            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }


        // ----------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

}]);
