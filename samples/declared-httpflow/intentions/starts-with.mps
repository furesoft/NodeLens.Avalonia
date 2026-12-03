<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="55a100c0-596b-4b42-823d-603d2243423a" name="add-starts-with-assertion">
  <nodes>
    <node id="89b90ec9-f334-4a3b-b480-0674bc2dda25" concept="Intent.Rule">
      <properties>
        <conceptKey>HTTPFlow.Request</conceptKey>
        <label>Add starts with assertion</label>
        <description>Adds an assertion of this kind to the request the caret is in.</description>
      </properties>
      <children role="action">
            <node id="511ba709-c69c-48ee-861e-4a1711df78a3" concept="Intent.Insert">
              <properties>
                <concept>HTTPFlow.Assertion</concept>
              </properties>
              <children role="presets">
                        <node id="eacb988b-b8e1-416f-ab81-9ac44f4fa755" concept="Intent.Preset">
                          <properties>
                            <slot>type</slot>
                            <value>Starts with</value>
                          </properties>
                        </node>
              </children>
            </node>
      </children>
    </node>
  </nodes>
</model>
