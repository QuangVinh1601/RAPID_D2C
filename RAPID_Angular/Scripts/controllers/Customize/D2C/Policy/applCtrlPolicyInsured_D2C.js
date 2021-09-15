app.controller('appCtrlPolicyInsured_D2C', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('appCtrlPolicyInsured', { $scope: $scope });


        
        //// ---------------------------------------------------------------------------------------------------------
        //// 2.1.3.0 (2021-4-23) BSOMPO
        //$scope.ddl_change = function (rec) {
        //    $scope.ddl_benefitlevel($scope.lov_benefitLevel, rec.BenefitLevel, rec.ProductCode);
        //};

        //$scope.lov_benefitlevel_f = [];
        //$scope.nm_benefitlevel = false;
        //$scope.ddl_benefitlevel = function (lov, value, prod_code) {
        //    if ($scope.client === "BSOMPO") {
        //        if (lov && prod_code) {
        //            $scope.lov_benefitlevel_f = [];
        //            $scope.nm_benefitlevel = false;
        //            var lov_r = [];

        //            // -----------------------------------------------------------------------------------------------------
        //            // Filter Benefit Level 
        //            if (Array.isArray($scope.lov_chgplan_rule)) {
        //                lov_r = $scope.lov_chgplan_rule.filter(function (x) {
        //                    return x.p == prod_code && x.bo == value;
        //                }).map(function (x) {
        //                    return x.bn;
        //                });
        //            }

        //            // 2.1.3.0 (2021-5-7)
        //            if ($scope.lov_chgplan_rule_prod.filter(function (x) { return x == prod_code; }).length == 0) {
        //                // If no rule setup for related prodcode, skip
        //                lov.forEach(function (x) {
        //                    if (x.prod_code) {
        //                        if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
        //                            $scope.lov_benefitlevel_f.push({
        //                                value: x.value,
        //                                disabled: x.disabled
        //                            });
        //                        }
        //                    }
        //                });
        //            } else {
        //                // Filter to allowed Benefit Level
        //                lov_r.push(value);      // include current benefit level
        //                lov.forEach(function (x) {
        //                    if (x.prod_code) {
        //                        if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
        //                            if (lov_r.indexOf(x.value) >= 0) {
        //                                $scope.lov_benefitlevel_f.push({
        //                                    value: x.value,
        //                                    disabled: x.disabled
        //                                });
        //                            }
        //                        }
        //                    }
        //                });
        //            }


        //            // ------------------------------------------------------------------------------------------------------------------
        //            // disable not allowed benefit level
        //            //// 2.1.0.0 (2020-8-23) Handle Null Value
        //            //lov.forEach(function (x) {
        //            //    if (x.prod_code) {
        //            //        if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
        //            //            $scope.lov_benefitlevel_f.push({
        //            //                value: x.value,
        //            //                disabled: x.disabled
        //            //            });
        //            //        }
        //            //    }
        //            //});

        //            //if (Array.isArray($scope.lov_chgplan_rule)) {
        //            //    var lov_r = $scope.lov_chgplan_rule.filter(function (x) {
        //            //        return x.p == prod_code && x.bo == value;
        //            //    }).map(function (x) {
        //            //        return x.bn;
        //            //    });
        //            //    if (lov_r.length > 0) {
        //            //        lov_r.push(value);
        //            //        $scope.lov_benefitlevel_f.forEach(function (x) {
        //            //            x.disabled = (lov_r.indexOf(x.value) >= 0) ? false : true;
        //            //        });

        //            //    }
        //            //}
        //            // --------------------------------------------------------------------------------------------------------------


        //            if ($scope.lov_benefitlevel_f.map(function (x) { return x.value; }).indexOf(value) < 0) {
        //                $scope.lov_benefitlevel_f.push(value);
        //                $scope.nm_benefitlevel = true;
        //            }

        //        }
        //    }
        //};

    }]);
