//// FlexGrid directive
//app.directive('appGrid', [ '$compile', '$interpolate', function ($compile, $interpolate) {

//    // functions
//    function getCellScope(panel, r, c) {
//        return {
//            $row: panel.rows[r],
//            $col: panel.rows[c],
//            $item: panel.rows[r].dataItem
//        };
//    }
//    function getCellTemplate(col) {
//        var tpl = col.cellTemplate;
//        if (tpl) {
//            tpl = tpl.replace(/ng\-style/g, 'style');
//            tpl = tpl.replace(/ class\=\"ng\-scope\"( \"ng\-binding\")?/g, '');
//            tpl = tpl.replace(/<span>\s*<\/span>/g, '');
//        }
//        return tpl;
//    }

//    // directive
//    return {
//        restrict: 'E',
//        replace: true,
//        transclude: true,
//        scope: {
//            control: '=',
//            columnDefinitions: "=",
//            itemsSource: '=',
//            childItemsPath: '=',
//            selectionMode: '=',
//            allowMerging: '=',
//            allowDragging: '=',
//            allowResizing: '=',
//            allowAddNew: '=',
//            rowHeaders: '=',
//            readOnly: '=',
//            isDisabled: '=',
            
//        },
//        template: '<div ng-transclude/>',
//        link: function (scope, element, attrs) {

//            // clean up element
//            element[0].innerHTML = '';

//            // create flexgrid
//            var control = new wijmo.grid.FlexGrid(element[0]);
//            scope.grid = control;
//            if (typeof (scope.control) !== 'undefined') {
//                scope.control = control;
//            }
//            if (!scope.$$phase) {
//                try {
//                    scope.$apply('control');
//                } catch (x) { }
//            }

//            // apply column info
//            if (scope.columnDefinitions && scope.columnDefinitions.length) {
//                control.autoGenerateColumns = false;
//                control.columns.clear();
//                for (var i = 0; i < scope.columnDefinitions.length; i++) {
//                    var c = new wijmo.grid.Column();
//                    var ci = scope.columnDefinitions[i];
//                    if (ci.binding) {
//                        c.binding = ci.binding;
//                        c.name = ci.name;
//                    }
//                    if (ci.name) c.name = ci.name;
//                    if (ci.type) c.dataType = wijmo.DataType[ci.type];
//                    if (ci.map) c.dataMap = ci.map;
//                    if (ci.format) c.format = ci.format;
//                    if (ci.header) c.header = ci.header;
//                    if (ci.width) c.width = (ci.width.indexOf('*') > -1) ? ci.width : ci.width * 1;
//                    if (ci.minWidth) c.minWidth = ci.minWidth * 1;
//                    if (ci.maxWidth) c.maxWidth = ci.maxWidth * 1;
//                    if (ci.align) c.align = ci.align;
//                    if (ci.allowDragging) c.allowDragging = ci.allowDragging == 'false' ? false : true;
//                    if (ci.allowResizing) c.allowResizing = ci.allowResizing == 'false' ? false : true;
//                    if (ci.allowMerging) c.allowMerging = ci.allowMerging == 'false' ? false : true;
//                    if (ci.readOnly) c.isReadOnly = ci.readOnly == 'false' ? false : true;
//                    if (ci.aggregate) c.aggregate = wijmo.Aggregate[ci.aggregate];
//                    if (ci.cellTemplate) c.cellTemplate = ci.cellTemplate;
//                    if (ci.cellStyle) c.cellStyle = ci.cellStyle;
//                    control.columns.push(c);
//                }
//            }

//            // honor cell templates
//            var controlItemFormatter = control.itemFormatter;
//            control.itemFormatter = function (panel, r, c, cell) {

//                // call original formatter if any
//                if (controlItemFormatter) {
//                    controlItemFormatter(panel, r, c, cell);
//                }

//                // apply directive template and style
//                if (panel.cellType == wijmo.grid.CellType.Cell) {
//                    var col = panel.columns[c],
//                        tpl = getCellTemplate(col);

//                    // apply cell template
//                    if (tpl) {

//                        // build cell scope
//                        var cellScope = getCellScope(panel, r, c);
//                        var html = $interpolate(tpl)(cellScope);

//                        // assign result to cell and compile it so ng-click works
//                        cell.innerHTML = html;
//                        $compile(cell)(scope.$parent);
//                    }

//                    // apply cell style
//                    if (col.cellStyle) {

//                        // build cell style object
//                        var cellStyle = col.cellStyle,
//                            cellScope = getCellScope(panel, r, c),
//                            style = scope.$parent.$eval(cellStyle, cellScope);

//                        // apply style to cell
//                        if (style) {
//                            for (var key in style) {
//                                cell.style[key] = style[key];
//                            }
//                        }
//                    }
//                }
//            }

//            // apply properties
//            scope.$watch('itemsSource', function () {
//                if (scope.itemsSource != null) {
//                    control.itemsSource = scope.itemsSource;
//                }
//            });
//            scope.$watch('childItemsPath', function () {
//                if (scope.childItemsPath != null) {
//                    control.childItemsPath = scope.childItemsPath;
//                }
//            });
//            scope.$watch('selectionMode', function () {
//                if (scope.selectionMode != null) {
//                    control.selectionMode = wijmo.grid.SelectionMode[scope.selectionMode];
//                }
//            });
//            scope.$watch('allowMerging', function () {
//                if (scope.allowMerging != null) {
//                    control.allowMerging = wijmo.grid.AllowMerging[scope.allowMerging];
//                }
//            });
//            scope.$watch('allowDragging', function () {
//                if (scope.allowDragging != null) {
//                    control.allowDragging = wijmo.grid.AllowDragging[scope.allowDragging];
//                }
//            });
//            scope.$watch('allowResizing', function () {
//                if (scope.allowResizing != null) {
//                    control.allowResizing = wijmo.grid.AllowResizing[scope.allowResizing];
//                }
//            });
//            scope.$watch('allowAddNew', function () {
//                if (scope.allowAddNew != null) {
//                    control.allowAddNew = scope.allowAddNew;
//                }
//            });
//            scope.$watch('readOnly', function () {
//                if (scope.readOnly != null) {
//                    control.isReadOnly = scope.readOnly;
//                }
//            });
//            scope.$watch('rowHeaders', function () {
//                if (scope.rowHeaders == false) {
//                    control.rowHeaders.columns.clear();
//                }
//            });
//            // Disabled
//            scope.$watch('isDisabled', function () {
//                if (scope.isDisabled != null) {
//                    control.isDisabled = scope.isDisabled;
//                }
//            });
         

//        },
//        controller: function ($scope) {
//            var scope = $scope;
//            var columns = $scope.columns = [];
//            this.addColumn = function (columnScope) {
//                columns.push(columnScope);
//            }
//            this.setDataMap = function (columnScope) {
//                if (columnScope.map && columnScope.binding && scope.grid) {
//                    var column = scope.grid.columns.getColumn(columnScope.binding);
//                    if (column) {
//                        column.dataMap = columnScope.map;
//                    }
//                }
//            }
//        }
//    }
//}]);
//app.directive('appGridColumn', function () {
//    return {
//        restrict: 'E',
//        require: '^appGrid',
//        replace: true,
//        transclude: true,
//        scope: {
//            name: '@',
//            type: '@',
//            map: '=',
//            binding: '@',
//            format: '@',
//            header: '@',
//            width: '@',
//            minWidth: '@',
//            maxWidth: '@',
//            align: '@',
//            allowDragging: '@',
//            allowResizing: '@',
//            allowMerging: '@',
//            readOnly: '@',
//            aggregate: '@'
//        },
//        template: '<div ng-transclude/>',
//        compile: function (element, attrs) {
//            return this.link;
//        },
//        link: function (scope, element, attrs, grid) {

//            // get column template (HTML content)
//            var tpl = element[0].innerHTML;
//            if (tpl) {
//                scope.cellTemplate = tpl;
//            }

//            // get column style
//            var style = attrs['ngStyle'];
//            if (style) {
//                scope.cellStyle = style;
//            }

//            // add column scope to parent grid
//            grid.addColumn(scope);

//            // update column's data map
//            scope.$watch('map', function () {
//                if (scope.map) {
//                    grid.setDataMap(scope);
//                }
//            });
//        }
//    }
//});