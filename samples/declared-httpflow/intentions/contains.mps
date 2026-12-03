<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="9853b9c2-ba7b-497f-8e2a-2231695e46c8" name="add-contains-assertion">
  <nodes>
    <node id="6436f249-faf6-428d-b82c-e64ea4947c81" concept="Intent.Rule">
      <properties>
        <conceptKey>HTTPFlow.Request</conceptKey>
        <label>Add contains assertion</label>
        <description>Adds an assertion of this kind to the request the caret is in.</description>
      </properties>
      <children role="action">
            <node id="30babb5e-ad37-4777-8e05-2ef2d1c3b7de" concept="Intent.Insert">
              <properties>
                <concept>HTTPFlow.Assertion</concept>
              </properties>
              <children role="presets">
                        <node id="70b6870e-f263-4948-84ce-891167bafc53" concept="Intent.Preset">
                          <properties>
                            <slot>type</slot>
                            <value>Contains</value>
                          </properties>
                        </node>
              </children>
            </node>
      </children>
    </node>
  </nodes>
</model>
