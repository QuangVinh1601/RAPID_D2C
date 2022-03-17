// 2.0.11.0 (2019-12-10)
// based angucomplete-alt
app.directive('autoCompleteBox', ['$compile', function ($compile) {
    return {
        restrict: 'EA',
        replace: true,
        scope: {
            show: "=",                    // Visible/Hide the entire widget
            objectModel: "=",             // binding data
            objectField: "@",
            enabled: "=",                 // Enable/Disable the entire widget
            ctrlId: "@",                  // ElementId
            ctrlName: "@",                // Input Name
            apiUrl: "=",                  // Data API Url
            tokenHeader: "=",             // Antiforgery Token at Web Page
        },
        controller: ['$scope', '$http', '_service', function ($scope, $http, _service) {
            $scope.onRemoteApiHandler = function (filter, timeoutPromise) {

                var config = {
                    url: $scope.apiUrl,
                    method: 'POST',             // 2.2.1.0 (2022-3-14)
                    data: {
                        filter: filter,
                        objmodel: _service.encryptRecordFields($scope.objectModel)
                    },                          // 2.2.1.0 (2022-3-14)
                    timeout: timeoutPromise,
                    headers: $scope.tokenHeader
                };
                return $http(config);
            };

            $scope.onInputChanged = function (str) {
                // ------------------------------------------------------------------------------------------------
                // Workaround it cannot bind $scope variable to autocomplete input value
                // get query string bind to model first
                if ($scope.objectModel && $scope.objectField) {
                    if ($scope.objectModel[$scope.objectField] != str) {
                        $scope.objectModel[$scope.objectField] = str;
                    }
                }
            };

        }],
        link: function (scope, element, attrs) {

            // ---------------------------------------------------------------------------------------------------
            // Binding Data SelectedObject
            scope.sel = {
                data: null
            };

            scope.id_suffix = "_" + Math.random().toString(36).slice(-5);       // 2.0.11.0 (2019-12-13)

            scope.$watchCollection('sel.data', function (newVal, oldVal, scope) {
                if (scope.objectModel && scope.objectField) {
                    if (newVal) {
                        if (newVal.description && (typeof scope.objectModel[scope.objectField] !== undefined)) {
                            scope.objectModel[scope.objectField] = newVal.description.s;
                        }
                    }
                }
            });

            scope.$on('auto-complete-box:init-value', function (event, elementId, newval) {
                if (elementId) {
                    if (elementId == scope.ctrlId) {
                        // 2.0.11.0 (2019-12-13)
                        scope.$broadcast('angucomplete-alt:clearInput', elementId + scope.id_suffix);
                        scope.$broadcast('angucomplete-alt:changeInput', elementId + scope.id_suffix, newval);
                    }
                }
            });


            // ------------------------------------------------------------------------------------------------
            // Element Template
            var template = " <div ";
            template += " angucomplete-alt ";

            if (typeof scope.show !== undefined) {
                template += " ng-if='show' ";           
            }

            if (typeof scope.enabled != undefined)
                template += " disable-input='!enabled' ";

            if (typeof scope.ctrlId !== undefined)
                template += " id='" + scope.ctrlId + scope.id_suffix + "' ";  // 2.0.11.0 (2019-12-13)

            if (typeof scope.ctrlName !== undefined)
                template += " input-name='" + scope.ctrlName + "' ";


            template += " placeholder='' ";
            template += " pause='100' ";
            template += " selected-object='sel.data' ";

            template += " remote-api-handler='onRemoteApiHandler' ";

            template += " input-changed='onInputChanged' ";

            template += " search-fields='s' ";
            template += " title-field='s' ";
            template += " minlength='1' ";
            template += " maxlength='50' ";
            template += " cleared-selected='true' ";
            template += " text-searching='false' ";
            template += " text-no-results='false' ";
            template += " input-class='form-control2' ";
            template += " match-class='highlight'> ";
            template += "</div>";

            var newElement = angular.element(template);
            $compile(newElement)(scope);
            element.replaceWith(newElement);


        }
    };
}]);
