app.controller('appCtrlPolicy_D2C', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlPolicy', { $scope: $scope });


        // ---------------------------------------------------------------------------------------------------------
        // Payment Express Create Token
        // 2.1.0 (2020-8-25)
        $scope.isPaymentExpress = function (accType, prodCode) {
            var ret = false;
            if (accType && prodCode && $scope.lov_accounttype) {
                var lst1 = $filter('filter')($scope.lov_accounttype, function (x) {         // case insensitive
                    var ret = false;
                    if (x && accType && prodCode) {
                        if (x.value && x.prod_code) {
                            ret = (x.value.toLowerCase() == accType.toLowerCase()) &&
                              (x.prod_code.toLowerCase() == prodCode.toLowerCase());
                        }
                    }
                    return ret;
                });
                if (lst1.length > 0) {
                   // ret = (lst1[0].key === 'IDX_ACCOUNTTYPE_PAYMENTEXPRESS');
                    ret = (lst1[0].key.indexOf('IDX_ACCOUNTTYPE_PAYMENTEXPRESS') > -1);      // 2.0.7.0 (2019-5-20)  Support Different PX Account Type
                }
            }
            return ret;
        };

        $scope.eventConfirmCreateTokenPxPay = "policy:confirm_create_token_pxpay";
        $scope.eventCancelCreateTokenPxPay = "policy:cancel_create_token_pxpay";
        $scope.onCreateTokenPxPay = function (oldVal) {
            $scope.$emit("messageBox:show",
           {
               clickAction1: $scope.eventConfirmCreateTokenPxPay,
               clickOption1: null,
               clickAction2: $scope.eventCancelCreateTokenPxPay,
               clickOption2: oldVal,
               convert: true,
               icon: 'warning',
               title: 'msg_title_CreateToken',
               content: 'msg_msg_CreateToken_PxPay',
               button1: 'btn_Yes',
               button2: 'btn_No',
               style_btn1: '',
               style_btn2: ''
           });
        };

        $scope.$on($scope.eventConfirmCreateTokenPxPay, function (s, e) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)


            $http({
                method: 'POST',
                url: 'Policy/PxPayGenerateRequest',
                headers: $scope.tokenHeader,
                data: { policy_id : $scope.Selected.PolicyId }
            }).then(function (response) {

                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    var qs = "id=" + $scope.Selected.PolicyId
                           + "&url=" + data.url
                        + "&session_id=" + data.session_id;
                    $scope.LocHrefWithToken(qs, "paymentexpress");

                    //var url = $scope.url.appPath + "paymentexpress?id=" + $scope.Selected.PolicyId
                    //                             + "&url=" + data.url
                    //                             + "&session_id=" + data.session_id;

                    //window.location.href = encodeURI(url);
                }
               
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        });

        $scope.$on($scope.eventCancelCreateTokenPxPay, function (s, e) {
            if (e) {
                $scope.Selected.AccountType = e.AccountType;
            }
        });


        // ---------------------------------------------------------------------------------------------------------
        // Account Type Changed
        $scope.changeAccountType = function (newVal, oldVal) {
            if (newVal) {
                if ($scope.isPaymentExpress(newVal.AccountType, newVal.ProductCode)) {
                    $scope.onCreateTokenPxPay(oldVal);            // Request for Create PxPay TokenId
                }

            }
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // 2.0.2.0 (2018-8-29)
        $scope.dgSelectionChangedCustomize = function (s, e) {
            if ($scope.Selected) {
                var rec = $scope.Selected;
                $scope.ddl_change(rec);
                if ($scope.syscfg.prodcode_readonly == false) {
                    $scope.ddl_productcode($scope.lov_productcode, rec.ProductCode, rec.ProductCode);
                }
            }
        };

        //------------------------------------------------------------------------------------------------------------------------------
        //Product Code
        $scope.lov_productcode_f = [];
        $scope.nm_productcode = false;
        $scope.ddl_productcode = function (lov, value, prod_code) {
            if (lov && prod_code) {
                $scope.lov_productcode_f = [];
                $scope.nm_productcode = false;
                lov.forEach(function (x) {
                    if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
                        $scope.lov_productcode_f.push(x.value);
                    }
                });
                if ($scope.lov_productcode_f.indexOf(value) < 0) {
                    $scope.lov_productcode_f.push(value);
                    $scope.nm_productcode = true;
                }
            }
        };

        //--------------------------------------------------------------------------------------------------------------------------------
        // 2.0.7.0 (2019-5-10)  Support Validate CC/DC Account Number Masking for D2C Only
        $scope.confirmUpdateCustomize = function () {
            if ($scope.client.toLowerCase() == "d2c") {
                $scope.checkValidateAccountNum();
            }
        };

        $scope.checkValidateAccountNum = function () {

            $scope.removeOption('skip_acc_num_validate');

            if ($scope.Selected) {
                var rec = $scope.Selected;
                if ($scope.checkAccountType(rec.AccountType, rec.ProductCode, 'IDX_ACCOUNTTYPE_CREDITCARD') ||
                    $scope.checkAccountType(rec.AccountType, rec.ProductCode, 'IDX_ACCOUNTTYPE_DEBITCARD')) {
                    if ((rec.AccountNum == rec.AccountNumPrev) && (rec.AccountNum.indexOf('*') > -1)) {
                        $scope.editItem.options.push({ key: 'skip_acc_num_validate', value: 'true' });
                    }
                }
            }
        };

       
        // ---------------------------------------------------------------------------------------------------
        // 2.1.3.0 (2021-4-23) BSOMPO
        // Filter value which cannot change Plan
        $scope.ddl_benefitlevel = function (lov, value, prod_code) {
            //if ($scope.client.toLowerCase() == "bsompo") {
            //    $scope.ddl_benefitlevel_bsompo(lov, value, prod_code);
            //} else {
            //    $scope.ddl_benefitlevel_org(lov, value, prod_code);
            //}
            $scope.ddl_benefitlevel_org(lov, value, prod_code);     // 2025-6-7
        }

        $scope.ddl_benefitlevel_bsompo = function (lov, value, prod_code) {
            if (lov && prod_code) {
                $scope.lov_benefitlevel_f = [];
                $scope.nm_benefitlevel = false;
                var lov_r = [];

                // -----------------------------------------------------------------------------------------------------
                // Filter Benefit Level 
                if (Array.isArray($scope.lov_chgplan_rule)) {
                    lov_r = $scope.lov_chgplan_rule.filter(function (x) {
                        return x.p == prod_code && x.bo == value;
                    }).map(function (x) {
                        return x.bn;
                    });
                }


                // 2.1.3.0 (2021-5-7)   
                if ($scope.lov_chgplan_rule_prod.filter(function (x) { return x == prod_code;}).length == 0) {
                    // If no rule setup for related prodcode, skip
                    lov.forEach(function (x) {
                        if (x.prod_code) {
                            if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
                                $scope.lov_benefitlevel_f.push({
                                    value: x.value,
                                    disabled: x.disabled
                                });
                            }
                        }
                    });
                } else {
                    // Filter to allowed Benefit Level
                    lov_r.push(value);      // include current benefit level
                    lov.forEach(function (x) {
                        if (x.prod_code) {
                            if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
                                if (lov_r.indexOf(x.value) >= 0) {
                                    $scope.lov_benefitlevel_f.push({
                                        value: x.value,
                                        disabled: x.disabled
                                    });
                                }
                            }
                        }
                    });
                }


                // ------------------------------------------------------------------------------------------------------------------
                // disable not allowed benefit level
                //// 2.1.0.0 (2020-8-23) Handle Null Value
                //lov.forEach(function (x) {
                //    if (x.prod_code) {
                //        if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
                //            $scope.lov_benefitlevel_f.push({
                //                value: x.value,
                //                disabled: x.disabled
                //            });
                //        }
                //    }
                //});

                //if (Array.isArray($scope.lov_chgplan_rule)) {
                //    var lov_r = $scope.lov_chgplan_rule.filter(function (x) {
                //        return x.p == prod_code && x.bo == value;
                //    }).map(function (x) {
                //        return x.bn;
                //    });
                //    if (lov_r.length > 0) {
                //        lov_r.push(value);
                //        $scope.lov_benefitlevel_f.forEach(function (x) {
                //            x.disabled = (lov_r.indexOf(x.value) >= 0) ? false : true;
                //        });
                      
                //    }
                //}
                // --------------------------------------------------------------------------------------------------------------


                if ($scope.lov_benefitlevel_f.map(function (x) { return x.value;  }).indexOf(value) < 0) {
                    $scope.lov_benefitlevel_f.push(value);
                    $scope.nm_benefitlevel = true;
                }


            }
        };

        $scope.ddl_benefitlevel_org = function (lov, value, prod_code) {
            if (lov && prod_code) {
                $scope.lov_benefitlevel_f = [];
                $scope.nm_benefitlevel = false;
                lov.forEach(function (x) {
                    // 2.1.0.0 (2020-8-23) Handle Null Value
                    if (x.prod_code) {
                        if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
                            $scope.lov_benefitlevel_f.push(x.value);
                        }
                    }
                });
                if ($scope.lov_benefitlevel_f.indexOf(value) < 0) {
                    $scope.lov_benefitlevel_f.push(value);
                    $scope.nm_benefitlevel = true;
                }
            }
        };
       

        // ------------------------------------------------------------------------------------------------------------------------------------------
        // 2.2.2.0 (2022-7-5)   EII
        $scope.getDetailsData = function (rec) {
            $scope.ddl_change(rec);
            $scope.getChangePlanDetails(rec);  // 2.1.3.0 (2021-4-30)

            if ($scope.toLower($scope.client) == "eii") {
                $scope.getRecurringPlan(rec);
            }

        };

        $scope.recurringPlan = {
            desc: null
        };

        $scope.getRecurringPlan = function (rec) {

            $scope.recurringPlan = {
                desc: null
            };

            $http({
                method: 'POST',
                url: 'Policy/GetRecurringPlan',
                headers: $scope.tokenHeader,
                data: { policyId: rec.PolicyId }
            }).then(function (response) {
                if (response.data && (rec.PolicyId == $scope.Selected.PolicyId)) {
                    var data = response.data;
                    if (data.desc) {
                        $scope.recurringPlan.desc = data.desc;
                    }
                }
            }, function (response) {

            });
        };

    }]);