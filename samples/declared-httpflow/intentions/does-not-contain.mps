<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="049984bd-1c5f-4a0d-9ac1-65b6ab480c4d" name="add-does-not-contain-assertion">
  <nodes>
    <node id="86ba4187-5fb0-4a02-b154-54757756ec24" concept="Intent.Rule">
      <properties>
        <conceptKey>HTTPFlow.Request</conceptKey>
        <label>Add does not contain assertion</label>
        <description>Adds an assertion of this kind to the request the caret is in.</description>
      </properties>
      <children role="action">
            <node id="a261f2c6-f05e-4617-a129-c7785fd79181" concept="Intent.Insert">
              <properties>
                <concept>HTTPFlow.Assertion</concept>
              </properties>
              <children role="presets">
                        <node id="8ecae477-5290-4cd0-87db-ce45a6d1686f" concept="Intent.Preset">
                          <properties>
                            <slot>type</slot>
                            <value>Does not contain</value>
                          </properties>
                        </node>
              </children>
            </node>
      </children>
    </node>
  </nodes>
</model>
