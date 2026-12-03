<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="b152964b-ebbd-417f-9fd1-c432653eb981" name="add-equals-assertion">
  <nodes>
    <node id="66cbccb3-9cf9-462b-9255-d67f9982f71a" concept="Intent.Rule">
      <properties>
        <conceptKey>HTTPFlow.Request</conceptKey>
        <label>Add equals assertion</label>
        <description>Adds an assertion of this kind to the request the caret is in.</description>
      </properties>
      <children role="action">
            <node id="66c8113f-45e2-4905-8b44-412836568e13" concept="Intent.Insert">
              <properties>
                <concept>HTTPFlow.Assertion</concept>
              </properties>
              <children role="presets">
                        <node id="28013b72-41d6-413b-997b-543e4e770d57" concept="Intent.Preset">
                          <properties>
                            <slot>type</slot>
                            <value>Equals</value>
                          </properties>
                        </node>
              </children>
            </node>
      </children>
    </node>
  </nodes>
</model>
