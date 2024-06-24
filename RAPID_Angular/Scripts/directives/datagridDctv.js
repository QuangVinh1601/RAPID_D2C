
// rewrite gridWrapper using by creating grid directly 
app.directive("gridWrapper", ["$compile", "$http", "$parse", "$filter" ,function ($compile, $http, $parse, $filter) {

    return {
        restrict: "EA",
        replace: true,
        transclude: true,
        scope: {
            id: "@",                    //  id for receive any angularjs event
            timeZone: "@",              //  Format date value as of the time zone
            contextMenu: "@",           //  Context Menu linked with flex grid rowheader
            childItemsPath: "=",        //  generate child rows in hierarchical grids.
            menuItmFmt: "&",            //  Formatting context menu when popup 
            ctrlName: "=",
            dgSetup: "=",
            columnDefinitions: "=",
            items: "=",
            tokenHeader: "=",           //  Antiforgery Token at Web Page
            formName: "=",              //  Use when return Column Width, Order information to Server
            appPath: "=",               //  .NET ~/
            lockScreen: "=",            //  disable Grid not get mouse and keyboard event
            enabled: "=",               //  
            selChanged: "&",            //  selectionChanged
            selChanging: "&",           //  selectionChanging
            cellEditEnded: "&",         //  cellEditEnded
            cellEditEnding: "&",        //  cellEditEnding
            rowEditEnded: "&",          //  rowEditEnded
            dblClick: "&",              //  dblClick Event on flexgrid
            itmFmt: "&",                //  itemFormatter
            //formatItem: "&",            //  formatItem
            resizedColumn: "&",         //  Resized Column

            showSort: "=",              //  Show Sorting Indicator
            sortingColumn: "&",         //  Sorting Column

            itemsSourceChanged: "&",    //  Items Source Changed (1.9.5.0) 
            frozenColumns: "=",          //  No of columns frozen (1.9.5.0)
            frozenRows: "=",             //  No of row frozen (1.9.5.0)

            scrollPositionChanged: "&",  //  scrollPositionChanged  (2.0.8.0)
            keyDown: "&",                //  keyDown (2.0.8.0)

            rowsDefaultSize: "=",        //   Default Height of the Row (2.0.9.0)

           

            //allowRowDragNDrop: "=",     //  Allow Row Drag and Drop
        },
        controller: ['$scope', function ($scope) {
            // If a column is dragged, report new column order to the server.
            $scope.dgDraggedColumn = function (s, e) {
                if (s) {
                    if (s._cols.length > 0) {
                        var dgci = [];
                        for (i = 0; i < s._cols.length; i++) {
                            dgci.push({ order: i + 1, binding: s._cols[i]._binding._path });
                        }
                        var url =  $scope.appPath + "Home/SaveDgcOrder";
                        var data = {
                            dgci: dgci,
                            form_name: $scope.formName
                        };
                        var config = {
                            url: url,
                            method: 'POST',
                            data: data,
                            headers: $scope.tokenHeader
                        };
                        $http(config);
                    }
                }
            }

            // If a column is resized, report new column width to the server.
            $scope.dgResizedColumn = function (s, e) {
                if (s) {
                    // console.log(e._rng._col);
                    var col = e._rng._col;
                    if (col > -1) {
                        var binding = s._cols[col]._binding._path;
                        var width = s._cols[col]._sz;
                        var url =  $scope.appPath + "Home/SaveDgcWidth";
                        var data = {
                            dgc: { binding: binding, width: width },
                            form_name: $scope.formName
                        };
                        var config = {
                            url: url,
                            method: 'POST',
                            data: data,
                            headers: $scope.tokenHeader
                        };
                        $http(config);
                    }
                }
            }
        }],
        template: '<div ng-transclude/>',
        link: function(scope, element, attributes, controller, linker) {

          
            // 2021-5-14
            //var status = {
            //    isScrolled: false
            //};

            //// TEST
            //if (scope.id) {
            //    console.log(scope.id);
            //}

            // host element for flexgrid
            var host = element[0];

            // clean up host
            host.innerHTML = '';

            // create flexgrid
            var control = new wijmo.grid.FlexGrid(host);
            scope.grid = control;
            
            // control name
            if (typeof (scope.ctrlName) !== 'undefined') {
                scope.ctrlName = control;
            }
          

            // use quickAutoSize (but this is available from Wijmo 2017 V3.
            if (control.quickAutoSize !== 'undefined') {
                control.quickAutoSize = true;           
            }


            // Show Sorting Indicator
            if (typeof (scope.showSort) !== 'undefined') {
                control.showSort = scope.showSort;
            }

            // Sorting Column
            control.sortingColumn.addHandler(function (s, e) {
                scope.sortingColumn({ s: s, e: e });
            });

            // 2.0.9.0 (2019-9-11)
            // Default Height of Rows
            if (typeof (scope.rowsDefaultSize) !== 'undefined') {
                control.rows.defaultSize = scope.rowsDefaultSize;
            }



            // apply column info
          //  applyColInfo(scope, control);

           //control.rows.defaultSize = 30;

            //// formatItem
            //control.formatItem.addHandler(function (s, e) {
            //    scope.formatItem({ s: s, e: e });
            //});


                    
            var bChangeTimeZone = false;
            if (scope.timeZone != undefined) {
                var localTimeZone = new Date().toString().match(/([-\+][0-9]+)\s/)[1];
                var serverTimeZone = scope.timeZone.replace(":", "");
                /*bChangeTimeZone = (localTimeZone !== serverTimeZone) ? true : false;*/
                bChangeTimeZone = true;  // WC 2024-6-14   Parse DateTime by our own.
            }

         

            // itemFormatter
            control.itemFormatter = function (panel, r, c, cell) {

                // -------------------------------------------------------------------------------------
                // Allow Row Drag and Drop
                //if (scope.allowRowDragNDrop) {
                //    if (panel.cellType == wijmo.grid.CellType.Cell) {
                //        cell.draggable = true;
                //        cell.droppable = true;
                //    }
                //}

                // If ContextMenu is defined, customize rowHeader like a button with chevron-down for calling 
                // up context menu.
                if (panel.cellType == wijmo.grid.CellType.RowHeader && scope.contextMenu != undefined) {
                    cell.innerHTML = "<div><span class=\"glyphicon glyphicon-chevron-down\"></span></div>";
                }

                // By default, date field will offset time from client machine's timezone.
                // If timezone is defined, offset date field from input timezone.
                if (bChangeTimeZone) {
                    if (panel.cellType == wijmo.grid.CellType.Cell &&
                        scope.timeZone != undefined &&
                        c > -1 && r > -1 &&
                        scope.columnDefinitions &&
                        scope.columnDefinitions.length) {
                        if (scope.columnDefinitions[c].datatype == 'Date' && scope.columnDefinitions[c].format && scope.columnDefinitions[c].binding) {
                            if (control.itemsSource._view != undefined) {
                                var rec = control.itemsSource._view[r];
                                var binding = scope.columnDefinitions[c].binding;
                                if (rec != undefined && binding != undefined) {             // 1.9.7.0 (2018-7-20)
                                    if (rec[binding]) {
                                        var format = scope.columnDefinitions[c].format.replace("tt", "a");   // input .NET date format but need to convert angularjs date format
                                        var timeZone = scope.timeZone;
                                        var value = $filter('date')(rec[binding], format, timeZone);   // use angularjs filter to convert date string
                                        cell.innerHTML = "<div>" + value + "</div>";
                                    }
                                }
                            }
                        }
                    }
                }

                // Here is for customizing row cell per different controller.
                scope.itmFmt({ panel: panel, r: r, c: c, cell: cell });
            };

            // selectionChanging
            control.selectionChanging.addHandler(function (s, e) {
                scope.selChanging({ s: s, e: e });
            });

            // selectionChanged
            control.selectionChanged.addHandler(function (s, e) {
                scope.selChanged({ s: s, e: e });
            });

            // cellEditEnded
            control.cellEditEnded.addHandler(function (s, e) {
                scope.cellEditEnded({ s: s, e: e });
            });

            // cellEditEnding
            control.cellEditEnding.addHandler(function (s, e) {
                scope.cellEditEnding({ s: s, e: e });
            });

            // rowEditEnded
            control.rowEditEnded.addHandler(function (s, e) {
                scope.rowEditEnded({ s: s, e: e });
            });


            // draggedColumn
            control.draggedColumn.addHandler(function (s, e) {
                scope.dgDraggedColumn(s,e);
            });

            // resizedColumn
            control.resizedColumn.addHandler(function (s,e) {
                scope.dgResizedColumn(s, e);            // Internal
                scope.resizedColumn({ s: s, e: e });    // External Call
            });

            // updatedView
            control.updatedView.addHandler(function (s, e) {
                //control.autoSizeRows();
                //s.autoSizeRow(e.row);
                //if (e.row) {
                //    console.log(e);
                //}
                
            });

            // 1.9.5.0 (2018-6-4)
            // itemsSourceChanged   
            control.itemsSourceChanged.addHandler(function (s, e) {
                scope.itemsSourceChanged({ s: s, e: e });
            });

            
            // 2.0.8.0 (2019-8-22)
            // scrollPositionChanged
            control.scrollPositionChanged.addHandler(function (s,e) {
                scope.scrollPositionChanged({ s: s, e: e });
                //status.isScrolled = true;        // 2021-5-14
            });


            // -------------------------------------------------------------------------------------
            // Allow Row Drag and Drop
            //if (scope.allowRowDragNDrop && host) {

            //    var dragRow = null;
            //    var dragColumn = null;
            //    var dropRow = null;

            //    // Mouse Down
            //    host.addEventListener('mousedown', function (e) {
            //        var ht = control.hitTest(e);
            //        if (ht.cellType == wijmo.grid.CellType.Cell) {
            //          //  e.stopPropagation();
            //        };
            //    }, true);

            //    // DragStart
            //    host.addEventListener('dragstart', function (e) {
            //        dragRow = null;
            //        var ht = control.hitTest(e);
            //        if (ht.cellType == wijmo.grid.CellType.Cell) {
            //            dragRow = ht.row;
            //            e.dataTransfer.effectAllowed = 'copy';
            //        };
            //    });

            //    // DragOver
            //    host.addEventListener('dragover', function (e) {
            //        if (dragRow != null) {
            //            var ht = control.hitTest(e);
            //            if (ht.cellType == wijmo.grid.CellType.Cell) {
            //                dropRow = ht.row;
            //            }
            //            e.dataTransfer.dropEffect = 'copy';
            //            e.preventDefault();
            //        }
            //    });

            //    // Drop
            //    host.addEventListener('drop', function (e) {
            //        if (dragRow != null) {
            //            control.rows.moveElement(dragRow, dropRow);
            //        }
            //    });
            //}


            // dblClick:
            // Reference: http://wijmo.com/topic/flexgrid-doubleclicktap-performance-questions/
            // Demo: http://jsfiddle.net/Wijmo5/w7s1annt/
            // Listen to Double Click expect RowHeader
            if (host) {
               host.addEventListener('dblclick', function (e) {
                   e.preventDefault();
                   var ht = control.hitTest(e);
                   if (ht.cellType != wijmo.grid.CellType.RowHeader) {
                        scope.dblClick({s: control, e: e});
                    }
                });
            }

            // click
            // Listen to Single Click for RowHeader linking with Context Menu linked 
            if (host) {
                host.addEventListener('click', function (e) {
                    e.preventDefault();
                    var elem = e.target;
                    var ht = control.hitTest(e);
                    if (ht.cellType == wijmo.grid.CellType.RowHeader && scope.contextMenu != undefined) {
                        invokeMenu(scope, control, scope.contextMenu, e, ht._row);
                    }
                });
            }

            // 2.0.8.0 (2019-8-22)
            // key down
            if (host) {
                host.addEventListener('keydown', function (e) {
                  //  e.preventDefault();
                    scope.keyDown({ s: control, e: e });
                });
            }

           

            // resize (autoheight)
            if (control && scope.dgSetup.autoHeight != undefined) {
                if (scope.dgSetup.autoHeight.isEnabled == true) {
                    control.addEventListener(window, 'resize', function (e) {
                        adjGridHeight(element, scope, control);         // 2021-5-14
                    });
                }
            }

            // ----------------------------------------------------------------------------------------------------------
            // lockScreen
            scope.$watch('lockScreen', function () {
                if (scope.lockScreen != null) {
                    control.isDisabled = scope.lockScreen;      // using wijmo.grid.isDisabled to disable the control
                    element.css({ "opacity": 1 });              // override .wj-control[disabled] {opacity: 0.5; ...}
                }
            });

            // enabled
            scope.$watch('enabled', function () {
                if (scope.enabled != null) {
                    control.isDisabled = !scope.enabled;      // using wijmo.grid.isDisabled to disable the control directly (without change opacity)
                }
            });

            // frozenColumns
            scope.$watch('frozenColumns', function () {
                control.frozenColumns = (scope.frozenColumns) ? scope.frozenColumns : 0;
            });

            // frozenRows
            scope.$watch('frozenRows', function () {
                control.frozenRows = (scope.frozenRows) ? scope.frozenRows : 0;
            });

            // ------------------------------------------------------------------------------------------------------------------------------

            // items
            scope.$watch('items', function () {
                if (scope.items != null) {
                    control.itemsSource = scope.items;
                }
            });

            // childItemsPath
            scope.$watch('childItemsPath', function () {
                control.childItemsPath = scope.childItemsPath;      // 1.9.5.0 (2018-6-5)
            });

            // dgSetup
            scope.$watchCollection('dgSetup', function () {
                // selectionMode
                if (scope.dgSetup.selMode != null) {
                    control.selectionMode = wijmo.grid.SelectionMode[scope.dgSetup.selMode];
                }
                // isReadOnly
                if (scope.dgSetup.isReadOnly != null) {
                    control.isReadOnly = scope.dgSetup.isReadOnly;
                }
                // height or autoheight
                if (scope.dgSetup.height != null) {
                    var height = scope.dgSetup.height;
                    var maxHeight = (scope.dgSetup.maxHeight) ? scope.dgSetup.maxHeight : scope.dgSetup.height;
                    element.css({ "height": height, "max-height": scope.dgSetup.height });
                }
                if (scope.dgSetup.autoHeight != undefined) {
                    if (scope.dgSetup.autoHeight.isEnabled == true)
                        adjGridHeight(element, scope, control);      // WC 2021-5-14
                }

            });
           
            // Column Definitions
            scope.$watchCollection('columnDefinitions', function () {
                applyColInfo(scope, control);
            });

            // Request for Datagrid Resize
            scope.$on('datagrid:resize', function (s, e) {
                if (scope.id == e) {
                    if (scope.dgSetup.autoHeight.isEnabled == true) {
                      //  console.log('datagrid:resize');
                        adjGridHeight(element, scope, control);      // WC 2021-5-14
                    }
                        
                }
            });

            //// 2.0.3.0 (2018-11-20)
            //// Request for Refresh Datagrid View
            //scope.$on('datagrid:refresh_view', function (s, e) {
            //    if (scope.id == e) {
            //        //console.log('datagrid:refresh_view:' + e);
            //      //  refreshView(control);

            //    }
            //});

        }
    };

    // -------------------------------------------------------------------------------
    // Context Menu linked with flexgrid
    function applyColInfo(scope, control) {

        if (scope.columnDefinitions && scope.columnDefinitions.length) {
            control.autoGenerateColumns = false;
            control.columns.clear();
            for (var i = 0; i < scope.columnDefinitions.length; i++) {
                var c = new wijmo.grid.Column();
                var ci = scope.columnDefinitions[i];
                if (ci.binding) {
                    c.binding = ci.binding;
                    c.name = ci.name;
                }
                if (ci.name) c.name = ci.name;
                if (ci.type) c.dataType = wijmo.DataType[ci.type];
                //if (ci.map) c.dataMap = ci.map;
                if (ci.format) c.format = ci.format;
                if (ci.header) c.header = ci.header;
                if (ci.width) c.width = (ci.width.indexOf('*') > -1) ? ci.width : ci.width * 1;
                if (ci.minWidth) c.minWidth = ci.minWidth * 1;
                if (ci.maxWidth) c.maxWidth = ci.maxWidth * 1;
                if (ci.align) c.align = ci.align;
                if (ci.allowDragging) c.allowDragging = ci.allowDragging == 'false' ? false : true;
                if (ci.allowResizing) c.allowResizing = ci.allowResizing == 'false' ? false : true;
                if (ci.allowMerging) c.allowMerging = ci.allowMerging == 'false' ? false : true;
                if (ci.readOnly) c.isReadOnly = ci.readOnly == 'false' ? false : true;
                if (ci.aggregate) c.aggregate = wijmo.Aggregate[ci.aggregate];
                if (ci.cellTemplate) c.cellTemplate = ci.cellTemplate;
                if (ci.cellStyle) c.cellStyle = ci.cellStyle;
                if (ci.wordWrap) c.wordWrap = ci.wordWrap == 'false' ? false : true;

                // 2018-3-28  Input data map directly from config
                if (ci.mappingData) {
                    c.dataMap = new wijmo.grid.DataMap(ci.mappingData, 'id', 'value');
                }
             

                control.columns.push(c);
            }
        }

    }

    // update row id and invoke context Menu if defined.
    function invokeMenu(scope, control, contextMenu, ref, row) {
        var menuHost = document.getElementById(contextMenu);
        var menu = wijmo.Control.getControl(menuHost);
        var dropDown = menu._dropDown;

        var data = null;
        if (row > -1 && control) {
            // console.log(control._rows[row]._data);
            data = control._rows[row]._data;
        }

        if (menu.collectionView != undefined) {
            menu.collectionView.sourceCollection = scope.menuItmFmt({ row: row, data: data });
            menu.selectedIndex = -1;
        }
        showMenu(dropDown, ref);
        dropDown.focus();
    }

    function showMenu(popup, ref) {

        // make sure popup is a child of the body
        var p = popup.parentElement;
        if (p && p != document.body) {
            p.removeChild(popup);
            p = null;
        }
        if (!p) {
            document.body.appendChild(popup)
        }

        // calculate popup position
        wijmo.setCss(popup, {
            visibility: 'hidden',
            display: ''
        });

        var sz = popup.getBoundingClientRect(),
            left = 0,
            top = 0;

        // Get Click on element parent which is flexgrid RowHeader
        var rowHeader = ref.target.parentElement;
        if (rowHeader != undefined) {
            var sz1 = rowHeader.getBoundingClientRect();
            left = sz1.right;
            top = sz1.top;
        } else {
            left = ref.clientX - sz.width / 2;
            top = ref.clientY - sz.height / 2
        }

        // make sure popup is visible
        left = Math.max(0, Math.min(left, innerWidth - sz.width));
        top = Math.max(0, Math.min(top, innerHeight - sz.height));

        // show the popup
        wijmo.setCss(popup, {
            position: 'absolute',
            left: left + pageXOffset,
            top: top + pageYOffset,
            visibility: 'visible',
            display: ''
        });

    }

    // --------------------------------------------------------------------------------
    // Adjustment Height
    function adjGridHeight(element, scope, control) {
        //var windowHeight = window.innerHeight || document.documentElement.clientHeight || document.body.clientHeight;
        //var windowWidth = window.innerWidth || document.documentElement.clientWidth || document.body.clientWidth;

        var w = window,
        d = document,
        e = d.documentElement,
        g = d.getElementsByTagName('body')[0],
        windowWidth = w.innerWidth || e.clientWidth || g.clientWidth,
        windowHeight = w.innerHeight || e.clientHeight || g.clientHeight;

        var offsetHeight = 0;
        if (scope.dgSetup.autoHeight.offsetElements != undefined) {
            var length = scope.dgSetup.autoHeight.offsetElements.length;
            for (var i = 0; i < length; i++) {
                var target = scope.dgSetup.autoHeight.offsetElements[i];
                var elm = angular.element(document.querySelector(target))[0];

                // 1.9.1.0 (2018-4-13) Fix
                if (elm) {
                    if (typeof elm.getBoundingClientRect !== "undefined") {
                        var rect = elm.getBoundingClientRect();
                        var height = rect.height;
                        //  var height = elm.offsetHeight;
                        if (height != null) {
                            offsetHeight += height;
                            //console.log("height: " + height);
                        }
                    }
                } else {
                    //console.log("Not Found: " + target);
                }
            }
        }
        //console.log(windowHeight);

        var offHeightAdj = 0;
        if (scope.dgSetup.autoHeight.offHeightAdj != undefined)
            offHeightAdj = scope.dgSetup.autoHeight.offHeightAdj

        var offHeightAdjSM = 50;
        if (scope.dgSetup.autoHeight.offHeightAdjSM != undefined)
            offHeightAdjSM = scope.dgSetup.autoHeight.offHeightAdjSM

        var calHeight = 0;
        if (windowWidth <= 1024.0)        // use width to check monitor resolution 
            calHeight = windowHeight - offsetHeight - offHeightAdjSM;
        else
            calHeight = windowHeight - offsetHeight - offHeightAdj;

        var minHeight = 175;
        if (scope.dgSetup.autoHeight.minHeight != undefined)
            minHeight = scope.dgSetup.autoHeight.minHeight;

        var newHeight = (calHeight > minHeight) ? calHeight : minHeight;
        var oldHeight = element[0].offsetHeight;

        
        // 2.1.3.0 (2021-5-14)  Avoid from update too much due to difference between new and old height is too narrow.
        if (Math.abs(newHeight - oldHeight) >= 5) {
            element.css({ "height": newHeight });
            refreshView(control);                       // 2.0.3.0 (2018-11-20)
        }
       

    }

    // 2.0.3.0 (2018-11-20)
    // Refresh View
    function refreshView(control) {
        if (control) {
            if (control.collectionView) {
                if (typeof control.collectionView.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    control.collectionView.refresh();
            }
        }
    }

    // 2.1.3.0 (2021-5-13)   
    function detectIE() {
        var ua = window.navigator.userAgent;

        // Test values; Uncomment to check result …

        // IE 10
        // ua = 'Mozilla/5.0 (compatible; MSIE 10.0; Windows NT 6.2; Trident/6.0)';

        // IE 11
        // ua = 'Mozilla/5.0 (Windows NT 6.3; Trident/7.0; rv:11.0) like Gecko';

        // Edge 12 (Spartan)
        // ua = 'Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/39.0.2171.71 Safari/537.36 Edge/12.0';

        // Edge 13
        // ua = 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/46.0.2486.0 Safari/537.36 Edge/13.10586';

        // EDGE Chromuium
        // ua = Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/85.0.4183.102 Safari/537.36 Edg/85.0.564.51

        var msie = ua.indexOf('MSIE ');
        if (msie > 0) {
            // IE 10 or older => return version number
            return parseInt(ua.substring(msie + 5, ua.indexOf('.', msie)), 10);
        }

        var trident = ua.indexOf('Trident/');
        if (trident > 0) {
            // IE 11 => return version number
            var rv = ua.indexOf('rv:');
            return parseInt(ua.substring(rv + 3, ua.indexOf('.', rv)), 10);
        }

        var edge = ua.indexOf('Edge/');
        if (edge > 0) {
            // Edge (IE 12+) => return version number
            return parseInt(ua.substring(edge + 5, ua.indexOf('.', edge)), 10);
        }

        // 2.1.1.0  (2020-9-22)
        // EDGE Chromuium
        var edge = ua.indexOf('Edg/');
        if (edge > 0) {
            return parseInt(ua.substring(edge + 4, ua.indexOf('.', edge)), 10);
        }

        // other browser
        return false;
    }

}]);


