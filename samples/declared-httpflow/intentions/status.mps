<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="479aa893-92c6-4a26-a53e-185920483898" name="add-status-assertion">
  <nodes>
    <node id="f8aaaecd-7652-4ba9-8058-413f98f3d17f" concept="Intent.Rule">
      <properties>
        <conceptKey>HTTPFlow.Request</conceptKey>
        <label>Add status assertion</label>
        <description>Adds an assertion of this kind to the request the caret is in.</description>
      </properties>
      <children role="action">
            <node id="fe8ad998-bf51-4639-abab-871f922c0317" concept="Intent.Insert">
              <properties>
                <concept>HTTPFlow.Assertion</concept>
              </properties>
              <children role="presets">
                        <node id="6e8a0ac5-7749-42d1-986d-025ca1b325f6" concept="Intent.Preset">
                          <properties>
                            <slot>type</slot>
                            <value>Status</value>
                          </properties>
                        </node>
              </children>
            </node>
      </children>
    </node>
  </nodes>
</model>
